using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace csDBPF {
	/// <summary>
	/// An implementation of <see cref="DBPFEntry"/> for Exemplar and Cohort entries. Object data is stored in <see cref="ListOfProperties"/>.
	/// </summary>
	/// <see href="https://wiki.sc4devotion.com/index.php?title=EXMP"/>
	public class DBPFEntryEXMP : DBPFEntry {
		/// <summary>
		/// Stores if this entry has been decoded yet.
		/// </summary>
		private bool _isDecoded;

        /// <summary>
        /// The encoding type of this entry
        /// </summary>
        public DBPF.Encoding Encoding { get; private set;  }

        /// <summary>
        /// List of one or more <see cref="DBPFProperty"/> associated with this entry. Sorted by <see cref="DBPFProperty.ID"/>.
        /// </summary>
        public SortedList<uint, DBPFProperty> ListOfProperties { get; set; }

		/// <summary>
		/// The Parent Cohort for this exemplar.
		/// </summary>
		/// <see href="https://www.wiki.sc4devotion.com/index.php?title=Cohort"/>
		public TGI ParentCohort { get; set; }

		/// <summary>
		/// Determine if the file is Exemplar or Cohort.
		/// </summary>
		public bool IsCohort { get; set; }


        /// <summary>
        /// Create a new instance. Use when creating a new exemplar.
        /// </summary>
        /// <param name="tgi"></param>
        public DBPFEntryEXMP(TGI tgi) : base(tgi) {
            ListOfProperties = [];
            ParentCohort = new TGI(DBPFTGI.BLANKTGI);
        }

        //TODO add constructor for only listofprop, tgi+listofprop, tgi+parent, tgi+listofprop+parent

        /// <summary>
        /// Create a new instance. Use when reading an existing exemplar from a file.
        /// </summary>
        /// <param name="tgi"><see cref="DBPFTGI"/> object representing the entry</param>
        /// <param name="offset">Offset (location) of the entry within the DBPF file</param>
        /// <param name="size">Compressed size of data for the entry, in bytes. Uncompressed size is also temporarily set to this to this until the data is set</param>
        /// <param name="index">Entry position in the file, 0-n</param>
        /// <param name="bytes">Byte data for this entry</param>
        public DBPFEntryEXMP(TGI tgi, uint offset, uint size, uint index, byte[] bytes) : base(tgi, offset, size, index, bytes) {
			ListOfProperties = [];
			ParentCohort = new TGI(DBPFTGI.BLANKTGI);

			if (bytes[0] == 0x43) { //"C"
				IsCohort = true;
			}
		}



        /// <summary>
        /// Decompresses the exemplar/cohort instance and sets <see cref="ListOfProperties"/> as one or more <see cref="DBPFProperty"/> from a byte sequence.
        /// </summary>
        /// <remarks>
        /// Use when reading from a file.
        /// </remarks>
        public override void Decode() {
			if (_isDecoded) return;
            
			byte identifier;
            if (IsCompressed) {
                identifier = ByteData[13];
            } else {
                identifier = ByteData[3];
            }
            Encoding = (identifier == 0x54) ? DBPF.Encoding.Text : DBPF.Encoding.Binary; //0x54 = T, 0x42 = B

			byte[] dData;
			if (QFS.IsCompressed(ByteData)) {
				dData = QFS.Decompress(ByteData);
			} else {
				dData = ByteData;
			}

			//Read cohort TGI info and determine the number of properties in this entry
			uint parentCohortTID;
			uint parentCohortGID;
			uint parentCohortIID;
			uint propertyCount;
			int pos; //Offset position in dData. Initialized to the starting position of the properties after the header data
			if (Encoding == DBPF.Encoding.Binary) {
				parentCohortTID = BitConverter.ToUInt32(dData, 8);
				parentCohortGID = BitConverter.ToUInt32(dData, 12);
				parentCohortIID = BitConverter.ToUInt32(dData, 16);
				ParentCohort = new TGI(parentCohortTID, parentCohortGID, parentCohortIID);
				propertyCount = BitConverter.ToUInt32(dData, 20);
				pos = 24;
			} else {
				parentCohortTID = dData.ReadIntoUint(30, DBPF.Encoding.Text);
				parentCohortGID = dData.ReadIntoUint(41, DBPF.Encoding.Text);
				parentCohortIID = dData.ReadIntoUint(52, DBPF.Encoding.Text);
				ParentCohort = new TGI(parentCohortTID, parentCohortGID, parentCohortIID);
				propertyCount = dData.ReadIntoUint(75, DBPF.Encoding.Text);
				pos = 85;
			}

			if (propertyCount == 0) {
				LogError("Entry contains 0 properties.");
				return;
			}

			//Create the Property
			DBPFProperty? property;
			for (int idx = 0; idx < propertyCount; idx++) {
				property = DecodeProperty(dData, pos);
				if (property is null) {
					LogError($"Property #{idx} could not be decoded.");
					return;
				}

				//Can be an error if this property has duplicate entries which some files do have - skip any subsequent properties with same ID
				try {
                    ListOfProperties.Add(property.ID, property);
                } catch {
					LogError($"Property {DBPFUtil.ToHexString(property.ID)} is duplicated.");
				}

				//Determine which bytes to skip to get to the start of the next property
				if (Encoding == DBPF.Encoding.Binary) {
					if (property.NumberOfReps == 0) {
						pos += (DBPFProperty.LookupDataTypeLength(property.DataType) * (property.NumberOfReps+1)) + 9; //Additionally skip the 4 bytes for ID, 2 for DataType, 2 for KeyType, 1 unused byte
					} else {
						pos += (DBPFProperty.LookupDataTypeLength(property.DataType) * (property.NumberOfReps)) + 9; //Additionally skip the 4 bytes for ID, 2 for DataType, 2 for KeyType, 1 unused byte
					}
					
					if (property.NumberOfReps > 0) { //Skip 4 more for NumberOfValues
						pos += 4;
					}
				} else {
					pos = FindNextInstanceOf(dData, 0x0A, pos) + 1;
				}
			}

			//Lastly check to make sure we have ExemplarType (0x10) and ExemplarName (0x20) properties
			if (GetExemplarType() == DBPFProperty.ExemplarType.Error) {
				LogError("Missing property Exemplar Type.");
			}
            if (GetExemplarName() == null) {
                LogError("Missing property Exemplar Name.");
            }
        }



        /// <summary>
        /// Decodes either Binary or Text encoded data, and returns the property.
        /// </summary>
        /// <param name="dData">Decompressed data array</param>
        /// <param name="offset">Offset (location) to start reading from</param>
        /// <returns>A DBPFProperty, or <see langword="null"/> if it cannot be decoded</returns>
        private DBPFProperty? DecodeProperty(byte[] dData, int offset = 0) {
			if (Encoding == DBPF.Encoding.Binary) {
				return DecodeProperty_Binary(dData, offset);
			} else {
				return DecodeProperty_Text(dData, offset);
			}
		}
        /// <summary>
        /// Decodes the property from raw binary data at the given offset.
        /// </summary>
        /// <param name="dData">Decompressed data array</param>
        /// <param name="offset">Offset to start decoding from</param>
        /// <returns>A DBPFProperty, or <see langword="null"/> if it cannot be decoded</returns>
        private DBPFProperty? DecodeProperty_Binary(byte[] dData, int offset = 24) {

			//Check for exemplars with no properties. Later checks against dData.Length to account for extraneous bytes on the end of dData that do not correspond to valid properties of the property
			if (dData.Length <= 24) return null;

			//The first 24 bytes are features of the entry: ParentCohort TGI and property count. When examining a specific property in the entry we are not concerned about them.
			if (offset < 24) {
				offset = 24;
			}

			//Get the property ID
			if (offset + 4 > dData.Length) {
                LogError($"Offset of {offset} does not contain enough data to hold a property. Unable to decode property.");
                return null; 
			}
			uint propertyID = BitConverter.ToUInt32(dData, offset);
			offset += 4;

			//Get the data value type
			ushort valueType = BitConverter.ToUInt16(dData, offset);
            DBPFProperty.PropertyDataType dataType = (DBPFProperty.PropertyDataType) valueType;
			if (dataType is DBPFProperty.PropertyDataType.UNKNOWN) {
				LogError($"Property {DBPFUtil.ToHexString(propertyID)} has invalid data type. Unable to decode property.");
                return null;
            }
			offset += 2;

			//Get the property keyType
			if (offset + 2 > dData.Length) {
                LogError($"Property {DBPFUtil.ToHexString(propertyID)} has invalid key type. Unable to decode property.");
                return null; 
			}
			ushort keyType = BitConverter.ToUInt16(dData, offset);
			offset += 2;

            //Examine the keyType to determine how to set the values for the new property
            Array dataValues;
			uint countOfReps;
			//keyType == 0x80 ... this is one or more repetitions of the data type (2+ values of the data type)
			if (keyType == 0x80) {
				offset += 1; //There is a 1 byte unused flag
				countOfReps = BitConverter.ToUInt32(dData, offset);
				offset += 4;
				if (dataType == DBPFProperty.PropertyDataType.STRING) {
					dataValues = ByteArrayHelper.ToAString(dData, offset, (int) countOfReps).ToCharArray();
				}
				else if (dataType == DBPFProperty.PropertyDataType.FLOAT32) {
                    float[] floatVals = new float[countOfReps];
					for (int idx = 0; idx < countOfReps; idx++) {
                        floatVals[idx] = BitConverter.ToSingle(dData,offset);
						offset += 4;
					}
                    dataValues = floatVals;
                } 
				else {
					long[] longVals = new long[countOfReps];
					byte[] oneVal = new byte[8];
					for (int idx = 0; idx < countOfReps; idx++) {
						Array.Copy(dData, offset, oneVal, 0, DBPFProperty.LookupDataTypeLength(dataType));
                        longVals[idx] = BitConverter.ToInt64(oneVal);
                        offset += DBPFProperty.LookupDataTypeLength(dataType);
					}
					dataValues = longVals;
				}
			}

			//keyType == 0x00 ... this is 0 repetitions (just a single value of the data type)
			else {
				countOfReps = 0;
				offset += 1; //This one byte is number of value repetitions; seems to always be 0
				byte[] byteVals = new byte[8];
				Array.Copy(dData, offset, byteVals, 0, DBPFProperty.LookupDataTypeLength(dataType));
				if (dataType == DBPFProperty.PropertyDataType.STRING) {
					dataValues = ByteArrayHelper.ToAString(dData, offset, 1).ToCharArray();
                } else if (dataType == DBPFProperty.PropertyDataType.FLOAT32) {
                    dataValues = new float[] { BitConverter.ToSingle(byteVals) };
                } else {
                    dataValues = new long[] { BitConverter.ToInt64(byteVals) };
                }
				
			}

			//Create new decoded property then set ID and DataValues
			DBPFProperty newProperty;
			if (dataType == DBPFProperty.PropertyDataType.STRING) {
				newProperty = new DBPFPropertyString();
			} else if (dataType == DBPFProperty.PropertyDataType.FLOAT32) {
				if (countOfReps == 1 && dataValues.Length == 1) {
					LogError($"Property {DBPFUtil.ToHexString(propertyID)} contains a potential macOS TE bug.");
                }
                newProperty = new DBPFPropertyFloat();
            } else {
				newProperty = new DBPFPropertyLong(dataType);
            }
			newProperty.ID = propertyID;
			newProperty.Encoding = DBPF.Encoding.Binary;
            newProperty.SetTypedData(dataValues);
            return newProperty;
		}
        /// <summary>
        /// Decodes the property from raw text data at the given offset.
        /// </summary>
        /// <param name="dData">Decompressed data array</param>
        /// <param name="offset">Offset to start decoding from</param>
        /// <returns>A DBPFProperty, or <see langword="null"/> if it cannot be decoded</returns>
        private DBPFProperty? DecodeProperty_Text(byte[] dData, int offset = 85) {
			//The sequence 0D0A (i.e. {0x0D, 0x0A}) separates each piece of entry header information and each property

			//The first 8 bytes are the fileIdentifier, as usual (EQZT1### etc)
			//Next two bytes for the delimiter 0D0A
			//Parent Cohort is the text `ParentCohort=Key:{0x00000000,0x00000000,0x00000000}`
			//Next two bytes for the delimiter 0D0A
			//Number of properties is the text `PropCount=0x00000000`
			//Next two bytes for the delimiter 0D0A

			//Now comes the list of properties.
			//For each property hex ID preceded with 0x (for 10 bytes) then the format `:{"TextExemplarName"}=DataTypeName:NumberOfReps:{rep0,rep1,rep2}`
			//An example is `:{"Exemplar Type"}=Uint32:0:{0x00000002}`
			//If number of properties > 0 then rep list is comma separated, and for all but Float32 each rep is preceded with 0x
			//If data type if Float32, byte values are interpreted literally, e.g., {0x38, 0x31, 0x2E, 0x35} = {"8", "1", ".", "5"} -> 81.5

			//The first 85 bytes are features of the entry: ParentCohort TGI and property count. When examining a specific property in the entry we are not concerned about them.
			if (offset < 85) {
				offset = 85;
			}

			//Capture the Property ID
			offset += 2; //skip first "0x"
			uint propertyID = dData.ReadIntoUint(offset, DBPF.Encoding.Text);
			offset += 8;

			//Capture the DataType
			//Skip over the property name `:{"Exemplar Type"}=` or `:{"Bulldoze Cost"}=` are examples
			offset = FindNextInstanceOf(dData, (byte) SpecialChars.Equal, offset) + 1;
			int endPos = FindNextInstanceOf(dData, (byte) SpecialChars.Colon, offset); //this represents the ending position (offset) of whatever we are looking for
			string type = ByteArrayHelper.ToAString(dData, offset, endPos - offset);
			offset = endPos + 1;
            DBPFProperty.PropertyDataType dataType = DBPFProperty.LookupDataType(type);

			//Determine number of reps; Problem if countOfReps = 0, then the loop below will not execute. If one value, the loop should run just once. Be careful with the difference between the "number of values" and "number of repetitions".
			endPos = FindNextInstanceOf(dData, (byte) SpecialChars.Colon, offset);
            int countOfReps = dData.ReadIntoInt(offset, DBPF.Encoding.Text, endPos - offset);
			int countOfValues;
			if (countOfReps == 0) {
				countOfValues = 1;
			} else {
				countOfValues = countOfReps;
			}

			//Parse the text values into a byte array and set the property values equal to the array. Algorithm differs depending on if the data type is float, string, or other number.
			offset = FindNextInstanceOf(dData, (byte) SpecialChars.OpeningBrace, offset) + 1;
            Array dataValues;

			if (dataType == DBPFProperty.PropertyDataType.FLOAT32) {
                float[] floatVals = new float[countOfValues];
                float value;

				if (countOfReps == 1) {
					endPos = FindNextInstanceOf(dData, (byte) SpecialChars.ClosingBrace, offset);
					value = dData.ReadIntoFloat(offset, endPos - offset, DBPF.Encoding.Text);
					floatVals[0] = value;
				} 
				else {
					for (int rep = 0; rep < countOfReps; rep++) {
						int endRepPos;
						if (rep != countOfReps - 1) {//get all except last rep (aka reps appended by a comma)
							endRepPos = FindNextInstanceOf(dData, (byte) SpecialChars.Comma, offset);
						} else { //get the last rep in the list (rep appended by a closing bracket
							endRepPos = FindNextInstanceOf(dData, (byte) SpecialChars.ClosingBrace, offset);
						}

						//Precision of floats is ~6-9 digits so this number may be rounded or truncated
						value = dData.ReadIntoFloat(offset, endRepPos - offset, DBPF.Encoding.Text);
						floatVals[rep] = value;
						offset = endRepPos + 1;
					}
				}
				dataValues = floatVals;
			} 
			
			else if (dataType == DBPFProperty.PropertyDataType.STRING) {
				//strings are encoded with quotes, so we start one position after and end one position sooner to avoid incorporating them into the decoded string
				endPos = FindNextInstanceOf(dData, (byte) SpecialChars.ClosingBrace, offset) - 2;
				string result = ByteArrayHelper.ToAString(dData, offset+1, endPos - offset);
                dataValues = result.ToCharArray();
            } 
			
			else {
                long[] longVals = new long[countOfValues];
                for (int rep = 0; rep < countOfValues; rep++) {
					offset += 2; //skip "0x"
					long result = dData.ReadIntoLong(offset, DBPF.Encoding.Text, (DBPFProperty.LookupDataTypeLength(dataType) * 2));
                    longVals[rep] = result;
					offset += (DBPFProperty.LookupDataTypeLength(dataType) * 2) + 1; //skip comma
				}
                dataValues = longVals;
            }

			//Create new decoded property then set ID and DataValues
			DBPFProperty newProperty;
			if (dataType == DBPFProperty.PropertyDataType.STRING) {
				newProperty = new DBPFPropertyString();
			} else if (dataType == DBPFProperty.PropertyDataType.FLOAT32) {
                if (countOfReps == 1 && dataValues.Length == 1) {
                    LogError($"Property {DBPFUtil.ToHexString(propertyID)} contains a potential macOS TE bug.");
                }
                newProperty = new DBPFPropertyFloat();
			} else {
				newProperty = new DBPFPropertyLong(dataType);
			}
			newProperty.ID = propertyID;
			newProperty.Encoding = DBPF.Encoding.Text;
			newProperty.SetTypedData(dataValues);
			return newProperty;
        }
        /// <summary>
        /// Enumeration for special delimiting characters when reading text encoded properties.
        /// </summary>
        private enum SpecialChars : byte {
            Colon = 0x3A, // :
            Comma = 0x2C, // ,
            Equal = 0x3D, // =
            OpeningBrace = 0x7B, // {
            ClosingBrace = 0x7D, // }
            Quotation = 0x22 // "
        }



        /// <summary>
        /// Build <see cref="DBPFEntry.ByteData"/> from the current state of this instance.
        /// </summary>
		/// <param name="compress">Whether to compress the ByteData. Default is FALSE</param>
        public override void Encode(bool compress = false) {
            //If not decoded then assumed no changes have been made to the entry → decompressed size and compressed size are unchanged
            if (!_isDecoded) return;

            string id;
            if (IsCohort) {
                id = "C";
            } else {
                id = "E";
            }

            //Text Encoding
            if (Encoding == DBPF.Encoding.Text) {
                id += "QZT1###";

                StringBuilder sb = new StringBuilder();
                sb.Append(id + "\r\n");
                sb.Append($"ParentCohort=Key:{{{DBPFUtil.ToHexString(ParentCohort.TypeID)},{DBPFUtil.ToHexString(ParentCohort.GroupID)},{DBPFUtil.ToHexString(ParentCohort.InstanceID)}}}\r\n");
                sb.Append($"PropCount={DBPFUtil.ToHexString(ListOfProperties.Count)}\r\n");
                foreach (DBPFProperty prop in ListOfProperties.Values) {
                    sb.Append(ByteArrayHelper.ToAString(prop.ToBytes()));
                }
                ByteData = ByteArrayHelper.ToBytes(sb.ToString(), true);
                UncompressedSize = (uint) ByteData.Length;
            }

            //Binary Encoding
            else {
                id += "QZB1###";

                List<byte> bytes = new List<byte>();
                bytes.AddRange(ByteArrayHelper.ToBytes(id, true));
                bytes.AddRange(BitConverter.GetBytes(ParentCohort.TypeID));
                bytes.AddRange(BitConverter.GetBytes(ParentCohort.GroupID));
                bytes.AddRange(BitConverter.GetBytes(ParentCohort.InstanceID));
                bytes.AddRange(BitConverter.GetBytes(ListOfProperties.Count));
                foreach (DBPFProperty prop in ListOfProperties.Values) {
                    bytes.AddRange(prop.ToBytes());
                }
                ByteData = bytes.ToArray();
                UncompressedSize = (uint) ByteData.Length;
            }

            ByteData = QFS.Compress(ByteData);
        }



        /// <summary>
        /// Gets the Exemplar Type (0x00 - 0x2B) of the property. See <see cref="DBPFProperty.ExemplarType"/> for the full list.
        /// </summary>
        /// <returns>An <see cref="DBPFProperty.ExemplarType"/> if found; <see cref="DBPFProperty.ExemplarType.Error"/> if property is not found.</returns>
		/// <remarks>This is a shortcut for <c>Entry.GetProperty(0x10)</c>.</remarks>
        public DBPFProperty.ExemplarType GetExemplarType() {
			DBPFProperty? property = GetProperty(0x00000010);
			if (property is null) {
				return DBPFProperty.ExemplarType.Error;
			}

            //We know exemplar type can only hold one value, so grab the first one
			return (DBPFProperty.ExemplarType) (uint) property.GetTypedData(0);

        }



        /// <summary>
        /// Gets the Exemplar Name of the property.
        /// </summary>
        /// <returns>The Exemplar Name if found; <see cref="string.Empty"/> property is not found.</returns>
		/// <remarks>This is a shortcut for <c>Entry.GetProperty(0x20)</c>.</remarks>
        public string GetExemplarName() {
            DBPFProperty? property = GetProperty(0x00000020);
            if (property is null) {
                return string.Empty;
            }

            char[] chars = (char[]) property.GetTypedData();
            return new string(chars);
        }



        /// <summary>
        /// Lookup and return a property from a list of properties in the entry.
        /// </summary>
        /// <param name="propertyId">Id of the property to find.</param>
        /// <returns>A <see cref="DBPFProperty"/> of the match if found; otherwise, <see langword="null"/>.</returns>
        public DBPFProperty? GetProperty(uint propertyId) {
			if (ListOfProperties is null) {
				throw new InvalidOperationException("This entry must be decoded before it can be analyzed!");
			}
			ListOfProperties.TryGetValue(propertyId, out DBPFProperty? property);
			return property;
		}
        /// <summary>
        /// Lookup and return a property from a list of properties in the entry.
        /// </summary>
        /// <param name="name">Name of property to check. Name is case insensitive and ignores spaces.</param>
        /// <returns>A <see cref="DBPFProperty"/> of the match if found; otherwise, <see langword="null"/>.</returns>
        public DBPFProperty? GetProperty(string name) {
            uint id = XMLProperties.GetPropertyID(name);
            return GetProperty(id);
        }



        /// <summary>
        /// Evaluate whether this entry contains the specified property.
        /// </summary>
        /// <param name="name">Name of property to check. Name is case insensitive and ignores spaces.</param>
        /// <returns><see langword="true"/> if the property is present; otherwise <see langword="false"/>.</returns>
        public bool HasProperty(string name) {
            uint id = XMLProperties.GetPropertyID(name);
            return HasProperty(id);
        }
        /// <summary>
        /// Evaluate whether this entry contains the specified property.
        /// </summary>
        /// <param name="propertyId">Id of the property to check</param>
        /// <returns><see langword="true"/> if the property is present; otherwise, <see langword="false"/>.</returns>
        public bool HasProperty(uint propertyId) {
            if (ListOfProperties is null) {
                throw new InvalidOperationException("This entry must be decoded before it can be analyzed!");
            }
            return ListOfProperties.TryGetValue(propertyId, out _);
        }



        /// <summary>
        /// Add a property to this exemplar/cohort. If the property already exists no action is taken.
        /// </summary>
        /// <param name="prop">Property to add</param>
        public void AddProperty(DBPFProperty prop) {
			try {
				ListOfProperties.Add(prop.ID, prop);
			}
			catch (ArgumentException) {

			}
		}



		/// <summary>
		/// Update a property in this exemplar/cohort
		/// </summary>
		/// <param name="prop">Property to update</param>
		public void UpdateProperty(DBPFProperty prop) {
			try {
				ListOfProperties[prop.ID] = prop;
			}
			catch (KeyNotFoundException) {

			}

		}



		/// <summary>
		/// Update a property if it exists or add if it is not found.
		/// </summary>
		/// <param name="prop">Property to add or update</param>
		public void AddOrUpdateProperty(DBPFProperty prop) {
			try {
				ListOfProperties[prop.ID] = prop;
			}
			catch (KeyNotFoundException) {
				ListOfProperties.Add(prop.ID, prop);
			}
		}



		/// <summary>
		/// Remove a property to this exemplar/cohort. No action is taken if the property is not found.
		/// </summary>
		/// <param name="id">Property ID to remove</param>
		public void RemoveProperty(uint id) {
			try {
				ListOfProperties.Remove(id);
			}
			catch (KeyNotFoundException) {

			}
		}



		/// <summary>
		/// Removes all the properties from this cohort/exemplar.
		/// </summary>
		public void RemoveAllProperties() {
			ListOfProperties.Clear();
        }


        /// <summary>
        /// Finds the first instance of a given byte starting at the specified offset.
        /// </summary>
        /// <param name="data">Array to search in</param>
        /// <param name="byteToFind">Byte value to find</param>
        /// <param name="offset">Location in array to start at</param>
        /// <returns>Index of next occurrence of the target byte; 0 if byte is not found</returns>
        private static int FindNextInstanceOf(byte[] data, byte byteToFind, int offset = 0) {
            //return FindNextInstanceOf(data, byteToFind, offset);
			//TODO - replace this method with indexOf?

            for (int idx = offset; idx < data.Length; idx++) {
                if (data[idx] == byteToFind) {
                    return idx;
                }
            }
            return 0;
        }
    }
}
