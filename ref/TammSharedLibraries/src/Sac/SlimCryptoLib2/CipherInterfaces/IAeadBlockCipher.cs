namespace SlimCryptoLib2.CipherInterfaces
{
    /// <summary>An IAeadCipher based on an IBlockCipher.</summary>
    public interface IAeadBlockCipher : IAeadCipher
    {
        /// <returns>The block size for this cipher, in bytes.</returns>
        int GetBlockSize();

        /// <summary>The block cipher underlying this algorithm.</summary>
		IBlockCipher UnderlyingCipher { get; }
    }

    public interface IAeadCipher
    {
        /// <summary>The name of the algorithm this cipher implements.</summary>
        string AlgorithmName { get; }

        /// <summary>Initialise the cipher.</summary>
        /// <remarks>Parameter can either be an AeadParameters or a ParametersWithIV object.</remarks>
        /// <param name="forEncryption">Initialise for encryption if true, for decryption if false.</param>
        /// <param name="parameters">The key or other data required by the cipher.</param>
        void Init(bool forEncryption, object parameters);  // Modificato Clyde

        /// <summary>Add a single byte to the associated data check.</summary>
        /// <remarks>If the implementation supports it, this will be an online operation and will not retain the associated data.</remarks>
        /// <param name="input">The byte to be processed.</param>
        void ProcessAadByte(byte input);

        /// <summary>Add a sequence of bytes to the associated data check.</summary>
        /// <remarks>If the implementation supports it, this will be an online operation and will not retain the associated data.</remarks>
        /// <param name="inBytes">The input byte array.</param>
        /// <param name="inOff">The offset into the input array where the data to be processed starts.</param>
        /// <param name="len">The number of bytes to be processed.</param>
        void ProcessAadBytes(byte[] inBytes, int inOff, int len);
        /**
		* Encrypt/decrypt a single byte.
		*
		* @param input the byte to be processed.
		* @param outBytes the output buffer the processed byte goes into.
		* @param outOff the offset into the output byte array the processed data starts at.
		* @return the number of bytes written to out.
		* @exception DataLengthException if the output buffer is too small.
		*/
        int ProcessByte(byte input, byte[] outBytes, int outOff);

        /// <summary>
        /// Process a block of bytes from in putting the result into out.
        /// </summary>
        /// <param name="inBytes">the input byte array</param>
        /// <param name="inOff">the offset into the in array where the data to be processed starts</param>
        /// <param name="len">the number of bytes to be processed</param>
        /// <param name="outBytes">the output buffer the processed bytes go into</param>
        /// <param name="outOff">the offset into the output byte array the processed data starts at</param>
        /// <returns>the number of bytes written to out</returns>
        /// <exception cref="DataLengthException">if the output buffer is too small</exception>
        int ProcessBytes(byte[] inBytes, int inOff, int len, byte[] outBytes, int outOff);

        /// <summary>
        /// Finish the operation either appending or verifying the MAC at the end of the data
        /// </summary>
        /// <param name="outBytes">space for any resulting output data</param>
        /// <param name="outOff">offset into out to start copying the data at</param>
        /// <returns>number of bytes written into out</returns>
        /// <exception cref="InvalidOperationException">if the cipher is in an inappropriate state</exception>
        /// <exception cref="InvalidCipherTextException">if the MAC fails to match</exception>
        int DoFinal(byte[] outBytes, int outOff);

        /// <summary>
        /// Return the value of the MAC associated with the last stream processed
        /// </summary>
        /// <returns>MAC for plaintext data</returns>
        byte[] GetMac();

        /// <summary>
        /// Return the size of the output buffer required for a ProcessBytes an input of len bytes
        /// </summary>
        /// <param name="len">the length of the input</param>
        /// <returns>the space required to accommodate a call to ProcessBytes with len bytes of input</returns>
        int GetUpdateOutputSize(int len);

        /// <summary>
        /// Return the size of the output buffer required for a ProcessBytes plus a DoFinal with an input of len bytes
        /// </summary>
        /// <param name="len">the length of the input</param>
        /// <returns>the space required to accommodate a call to ProcessBytes and DoFinal with len bytes of input</returns>
        int GetOutputSize(int len);

        /// <summary>
        /// Reset the cipher to the same state as it was after the last init (if there was one).
        /// </summary>
        void Reset();
    }

    /// <remarks>Base interface for a symmetric key block cipher.</remarks>
    public interface IBlockCipher
    {
        /// <summary>The name of the algorithm this cipher implements.</summary>
        string AlgorithmName { get; }

        ///////////// <summary>Initialise the cipher.</summary>
        ///////////// <param name="forEncryption">Initialise for encryption if true, for decryption if false.</param>
        ///////////// <param name="parameters">The key or other data required by the cipher.</param>
        //////////void Init(bool forEncryption, ICipherParameters parameters);


        /// <summary>Initialise the cipher.</summary>
        /// <param name="forEncryption">Initialise for encryption if true, for decryption if false.</param>
        /// <param name="parameters">The key or other data required by the cipher.</param>
        void Init(bool forEncryption, object parameters); // Modificato Clyde


        /// <returns>The block size for this cipher, in bytes.</returns>
        int GetBlockSize();

        /// <summary>Process a block.</summary>
        /// <param name="inBuf">The input buffer.</param>
        /// <param name="inOff">The offset into <paramref>inBuf</paramref> that the input block begins.</param>
        /// <param name="outBuf">The output buffer.</param>
        /// <param name="outOff">The offset into <paramref>outBuf</paramref> to write the output block.</param>
        /// <exception cref="DataLengthException">If input block is wrong size, or outBuf too small.</exception>
        /// <returns>The number of bytes processed and produced.</returns>
        int ProcessBlock(byte[] inBuf, int inOff, byte[] outBuf, int outOff);

    }

    public interface IBlockCipherMode : IBlockCipher
    {
        /// <summary>
        /// Return the <code cref="IBlockCipher"/> underlying this cipher mode
        /// </summary>
        IBlockCipher UnderlyingCipher { get; }

        /// <summary>
        /// Indicates whether this cipher mode can handle partial blocks
        /// </summary>
        bool IsPartialBlockOkay { get; }

        /// <summary>
        /// Reset the cipher mode to the same state as it was after the last init (if there was one)
        /// </summary>
        void Reset();
    }

    public interface IBlockCipherPadding
    {
        /// <summary>Add padding to the passed in block.</summary>
        /// <param name="input">the block to add padding to.</param>
        /// <param name="inOff">the offset into the block the padding is to start at.</param>
        /// <returns>the number of bytes of padding added.</returns>
        int AddPadding(byte[] input, int inOff);

    }
}
