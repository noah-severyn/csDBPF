using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using csDBPF.Properties;
using static csDBPF.DBPFProperty;

namespace csDBPF {
	/// <summary>
	/// Represents a property storing a string value.
	/// </summary>
	public class DBPFPropertyString : DBPFProperty {	
		/// <summary>
		/// Hexadecimal identifier for this property. <see cref="XMLExemplarProperty"/> and <see cref="XMLProperties.AllProperties"/>. 
		/// </summary>
		public override uint ID { get; set; }

        /// <summary>
        /// The <see cref="PropertyDataType"/> for this property.
        /// </summary>
        public override PropertyDataType DataType { get; }

        /// <summary>
        /// The number of repetitions of <see cref="PropertyDataType"/> this property has. This informs (in part) how many bytes to read for this property. Initialized to 0.
        /// </summary>
        /// <remarks>
        /// Determining the count partially depends on the encoding type. For binary encoded string-type properties: length of string. For text encoded string-type properties: always 1.
        /// </remarks>
        public override int NumberOfReps { get; private protected set; }

		/// <summary>
		/// Specifies the encoding style (Binary or Text) of the property.
		/// </summary>
		/// <remarks>
		/// This property affects <see cref="NumberOfReps"/>. This also determines how this property will be written to file. 
		/// </remarks>
		public override DBPF.Encoding Encoding { get; set; }

        /// <summary>
        /// The data value stored in this property.
        /// </summary>
        private char[] _dataValues;




        /// <summary>
        /// Construct a new DBPFProperty with a string data type.
        /// </summary>
        /// <param name="encoding">Text or Binary encoding type</param>
        public DBPFPropertyString(DBPF.Encoding encoding = DBPF.Encoding.Binary) {
			DataType = PropertyDataType.STRING;
			Encoding = encoding;
			NumberOfReps = 0;
		}
		/// <summary>
		/// Construct a DBPFProperty with a string data type holding a specified string.
		/// </summary>
		/// <param name="value">String to set</param>
		/// <param name="encoding">Text or Binary encoding type</param>
		public DBPFPropertyString(string value, DBPF.Encoding encoding = DBPF.Encoding.Binary) {
			DataType = PropertyDataType.STRING;
            _dataValues = value.ToCharArray();
			Encoding = encoding;
			if (Encoding == DBPF.Encoding.Text) {
				NumberOfReps = 1;
			} else {
				NumberOfReps = _dataValues.Length;
			}
        }
        /// <summary>
        /// Construct a DBPFProperty with a string data type holding a specified string.
        /// </summary>
        /// <param name="value">Chars to set</param>
        /// <param name="encoding">Text or Binary encoding type</param>
        public DBPFPropertyString(char[] value, DBPF.Encoding encoding = DBPF.Encoding.Binary) {
            DataType = PropertyDataType.STRING;
            _dataValues = value;
            Encoding = encoding;
            if (Encoding == DBPF.Encoding.Text) {
                NumberOfReps = 1;
            } else {
                NumberOfReps = _dataValues.Length;
            }
        }



        /// <inheritdoc/>
        public override string ToString() {
			StringBuilder sb = new StringBuilder();
			sb.Append($"ID: 0x{DBPFUtil.ToHexString(ID)}, ");
			sb.Append($"Type: {DataType}, ");
			sb.Append($"Reps: {NumberOfReps}, ");
			sb.Append($"Value: {_dataValues}");
			return sb.ToString();
		}


        /// <inheritdoc/>
        [Obsolete("Use .GetTypedData instead, which returns the data as an exact cast of this items data type, instead of just long/string/float.")]
        public override string GetData() {
			return _dataValues.ToString();
		}
        /// <inheritdoc/>
        [Obsolete("Use .GetTypedData instead, which returns the data as an exact cast of this items data type, instead of just long/string/float.")]
        public override string GetData(int position) {
            return _dataValues.ToString();
        }

        /// <inheritdoc/>
        public override Array GetTypedData() {
            return _dataValues;
        }

        /// <inheritdoc/>
        public override object GetTypedData(int position) {
            return _dataValues[position];
        }


        /// <inheritdoc/>
        [Obsolete("Use .SetTypedData instead, which validates the input data is of the exact type of this data type, instead of just long/string/float.")]
        public override void SetData(IEnumerable value) {
            SetTypedData(((string) value).ToCharArray());
        }
        /// <inheritdoc/>
        [Obsolete("Use .SetTypedData instead, which validates the input data is of the exact type of this data type, instead of just long/string/float.")]
        internal override void SetData(IEnumerable value, uint countOfReps) {
            SetData(value);
        }


        /// <inheritdoc/>
        public override void SetTypedData(Array value) {
            if (value is not char[]) {
                throw new ArgumentException($"Argument to DBPFPropertyString.SetData must be char[]. {value.GetType()} was provided.");
            }
            _dataValues = (char[]) value;
            if (Encoding == DBPF.Encoding.Text) {
                NumberOfReps = 1;
            } else {
                NumberOfReps = _dataValues.Length;
            }
        }


        /// <summary>
        /// Process the features and data values of this property into a byte array according to the set encoding type.
        /// </summary>
        /// <returns>A byte array encoding all information for this property</returns>
        public override byte[] ToBytes() {
			if (Encoding == DBPF.Encoding.Text) {
				StringBuilder sb = new StringBuilder();
				XMLExemplarProperty xmlprop = XMLProperties.GetXMLProperty(ID);
				sb.Append($"0x{DBPFUtil.ToHexString(ID)}:{{\"{xmlprop.Name}\"}}=String:1:{{");
				sb.Append($"\"{_dataValues.ToString()}\"");
				sb.Append("}\r\n");
				return ByteArrayHelper.ToBytes(sb.ToString(), true);
			} else {
				List<byte> bytes = new List<byte>();
				bytes.AddRange(BitConverter.GetBytes(ID));
				bytes.AddRange(BitConverter.GetBytes((ushort) DataType));
				bytes.AddRange(BitConverter.GetBytes((ushort) 0x80)); //String is always keyType = 0x80
				bytes.Add(0); //unused flag
				bytes.AddRange(BitConverter.GetBytes((uint) _dataValues.Length));
                foreach (char value in _dataValues) {
                    bytes.AddRange(BitConverter.GetBytes(value));
                }
                return bytes.ToArray();
			}
		}
	}
}
