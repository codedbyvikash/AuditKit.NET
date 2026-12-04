namespace AuditKit.AspNetCore.Streams;

/// <summary>
/// Captures limited response data while forwarding it.
/// </summary>
internal sealed class ResponseCaptureStream : Stream
{
    private readonly Stream _innerStream;
    private readonly MemoryStream _captureStream = new();
    private readonly int _maxCaptureSize;

    public bool IsTruncated { get; private set; }

    public ResponseCaptureStream(
        Stream innerStream,
        int maxCaptureSize)
    {
        _innerStream = innerStream;
        _maxCaptureSize = Math.Max(0, maxCaptureSize);
    }

    public override bool CanRead => false;

    public override bool CanSeek => false;

    public override bool CanWrite =>
        _innerStream.CanWrite;

    public override long Length =>
        throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    // Returns the captured response bytes.
    public byte[] GetCapturedBytes()
    {
        return _captureStream.ToArray();
    }

    // Captures data without exceeding the size limit.
    private void Capture(ReadOnlySpan<byte> buffer)
    {
        var remaining = _maxCaptureSize
                        - (int)_captureStream.Length;

        var count = Math.Min(
            Math.Max(remaining, 0),
            buffer.Length);

        if (count > 0)
        {
            _captureStream.Write(buffer[..count]);
        }

        if (count < buffer.Length)
        {
            IsTruncated = true;
        }
    }

    // Writes response data synchronously.
    public override void Write(
        byte[] buffer,
        int offset,
        int count)
    {
        _innerStream.Write(buffer, offset, count);

        Capture(buffer.AsSpan(offset, count));
    }

    // Writes response data asynchronously.
    public override async Task WriteAsync(
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken)
    {
        await _innerStream.WriteAsync(
            buffer,
            offset,
            count,
            cancellationToken);

        Capture(buffer.AsSpan(offset, count));
    }

    // Supports modern memory-based stream writes.
    public override async ValueTask WriteAsync(
        ReadOnlyMemory<byte> buffer,
        CancellationToken cancellationToken = default)
    {
        await _innerStream.WriteAsync(
            buffer,
            cancellationToken);

        Capture(buffer.Span);
    }

    // Forwards flush operations to the original stream.
    public override void Flush()
    {
        _innerStream.Flush();
    }

    public override Task FlushAsync(
        CancellationToken cancellationToken)
    {
        return _innerStream.FlushAsync(cancellationToken);
    }

    public override int Read(
        byte[] buffer,
        int offset,
        int count)
    {
        throw new NotSupportedException();
    }

    public override long Seek(
        long offset,
        SeekOrigin origin)
    {
        throw new NotSupportedException();
    }

    public override void SetLength(long value)
    {
        throw new NotSupportedException();
    }

    // Releases captured data without closing the response.
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _captureStream.Dispose();
        }

        base.Dispose(disposing);
    }
}