namespace StravaSDK.Clients;

/// <summary>
/// A wrapper stream that ensures proper disposal of HttpResponseMessage when the stream is disposed.
/// </summary>
/// <remarks>
/// Disposing or closing the wrapper disposes both the content stream and its <see cref="HttpResponseMessage"/>.
/// </remarks>
internal sealed class HttpResponseStream : Stream
{
    private readonly HttpResponseMessage _response;
    private readonly Stream _innerStream;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="HttpResponseStream"/> class.
    /// </summary>
    /// <param name="response">The response whose content stream is wrapped.</param>
    /// <param name="innerStream">The content stream to read from.</param>
    /// <exception cref="ArgumentNullException">Thrown when either argument is <c>null</c>.</exception>
    public HttpResponseStream(HttpResponseMessage response, Stream innerStream)
    {
        _response = response ?? throw new ArgumentNullException(nameof(response));
        _innerStream = innerStream ?? throw new ArgumentNullException(nameof(innerStream));
    }

    /// <inheritdoc />
    public override bool CanRead => _innerStream.CanRead;
    /// <inheritdoc />
    public override bool CanSeek => _innerStream.CanSeek;
    /// <inheritdoc />
    public override bool CanWrite => _innerStream.CanWrite;
    /// <inheritdoc />
    public override long Length => _innerStream.Length;
    /// <inheritdoc />
    public override long Position
    {
        get => _innerStream.Position;
        set => _innerStream.Position = value;
    }

    /// <inheritdoc />
    public override void Flush() => _innerStream.Flush();
    /// <inheritdoc />
    public override Task FlushAsync(CancellationToken cancellationToken) => _innerStream.FlushAsync(cancellationToken);

    /// <inheritdoc />
    public override int Read(byte[] buffer, int offset, int count) => _innerStream.Read(buffer, offset, count);
    /// <inheritdoc />
    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => _innerStream.ReadAsync(buffer, offset, count, cancellationToken);
    /// <inheritdoc />
    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) => _innerStream.ReadAsync(buffer, cancellationToken);

    /// <inheritdoc />
    public override long Seek(long offset, SeekOrigin origin) => _innerStream.Seek(offset, origin);
    /// <inheritdoc />
    public override void SetLength(long value) => _innerStream.SetLength(value);

    /// <inheritdoc />
    public override void Write(byte[] buffer, int offset, int count) => _innerStream.Write(buffer, offset, count);
    /// <inheritdoc />
    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => _innerStream.WriteAsync(buffer, offset, count, cancellationToken);
    /// <inheritdoc />
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default) => _innerStream.WriteAsync(buffer, cancellationToken);

    /// <inheritdoc />
    public override void Close()
    {
        if (!_disposed)
        {
            _innerStream.Close();
            _response.Dispose();
            _disposed = true;
        }
        base.Close();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _innerStream.Dispose();
            _response.Dispose();
            _disposed = true;
        }
        base.Dispose(disposing);
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (!_disposed)
        {
            await _innerStream.DisposeAsync();
            _response.Dispose();
            _disposed = true;
        }
        await base.DisposeAsync();
    }
}