// ============================================================================
// Trix SDK - Files & Media (multipart upload + binary download)
// ============================================================================
// Trix stores images and audio as first-class memories. This example uploads
// both via multipart requests and downloads the original bytes back:
//
//   Images: CreateFromImageAsync(...)  ->  GetImageBytesAsync / GetImageAsync
//   Audio:  CreateFromAudioAsync(...)  ->  GetAudioAsync (Stream)
//
// The SDK offers a byte[] convenience for images (GetImageBytesAsync); audio
// exposes the Stream (GetAudioAsync), so you drain it yourself — shown below.
//
// To keep the example self-contained it synthesises a 1x1 PNG and a short WAV
// tone in memory. In real code you would `File.OpenRead("photo.jpg")` instead.
//
// Prerequisites:
//   - .NET 8.0 or later
//   - A Trix API key (set TRIX_API_KEY environment variable)
//
// Run: dotnet run
// ============================================================================

using Trix;
using Trix.Models;

DotNetEnv.Env.Load();

Console.WriteLine("🖼️  Trix SDK - Files & Media\n");

using var client = TrixClient.FromEnvironment();

// ============================================================================
// 1. Upload an image (multipart) from bytes
// ============================================================================
Console.WriteLine("⬆️  Uploading a 1x1 PNG...");

var pngBytes = Convert.FromBase64String(
    "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==");

var image = await client.Memories.CreateFromImageAsync(
    pngBytes,
    "pixel.png",
    "image/png",
    new CreateImageMemoryRequest
    {
        Tags = ["files-demo"],
        Description = "A single transparent pixel",
        AutoTag = false,
    });
Console.WriteLine($"  ✅ Image memory: {image.Id} (type={image.Type}, {pngBytes.Length} bytes sent)");

// ============================================================================
// 2. Download the image back — byte[] convenience vs. Stream
// ============================================================================
Console.WriteLine("\n⬇️  Downloading the image...");

// Convenience: whole payload as a byte[].
var downloadedBytes = await client.Memories.GetImageBytesAsync(image.Id);
Console.WriteLine($"  • GetImageBytesAsync → {downloadedBytes.Length} bytes");

// Streaming: copy straight to disk without buffering the whole file in memory.
var imagePath = Path.Combine(Path.GetTempPath(), $"trix-{image.Id}.png");
long streamed = await SaveToFile(await client.Memories.GetImageAsync(image.Id), imagePath);
Console.WriteLine($"  • GetImageAsync → streamed {streamed} bytes to {imagePath}");

// ============================================================================
// 3. Upload audio (multipart) from a Stream
// ============================================================================
Console.WriteLine("\n⬆️  Uploading a short WAV tone...");

var wavBytes = BuildToneWav();
using var wavStream = new MemoryStream(wavBytes);
var audio = await client.Memories.CreateFromAudioAsync(
    wavStream,
    "tone.wav",
    "audio/wav",
    new Dictionary<string, object> { ["source"] = "files-demo" });
Console.WriteLine($"  ✅ Audio memory: {audio.Id} (type={audio.Type}, {wavBytes.Length} bytes sent)");
Console.WriteLine("     (Call client.Memories.TranscribeAsync(id) later for a transcript.)");

// ============================================================================
// 4. Download the audio back — audio only exposes a Stream
// ============================================================================
Console.WriteLine("\n⬇️  Downloading the audio...");
using var audioDownload = await client.Memories.GetAudioAsync(audio.Id);
using var audioBuffer = new MemoryStream();
await audioDownload.CopyToAsync(audioBuffer);
Console.WriteLine($"  • GetAudioAsync → drained {audioBuffer.Length} bytes from the stream");

// ============================================================================
// Clean up
// ============================================================================
Console.WriteLine("\n🗑️  Cleaning up...");
await client.Memories.DeleteAsync(image.Id);
await client.Memories.DeleteAsync(audio.Id);
if (File.Exists(imagePath)) File.Delete(imagePath);
Console.WriteLine("  ✅ Memories deleted, temp file removed");

Console.WriteLine("\n🎉 Files & Media Complete!");
Console.WriteLine("   You've learned: multipart image/audio upload, byte[] vs.");
Console.WriteLine("   streaming download, and where TranscribeAsync fits in.");
Console.WriteLine("\n📚 Next: Try 14-IdempotencyAndHeaders for the request pipeline!");

// ============================================================================
// Helper: copy a download stream to a file, returning the byte count
// ============================================================================
static async Task<long> SaveToFile(Stream source, string path)
{
    using (source)
    using (var file = File.Create(path))
    {
        await source.CopyToAsync(file);
        return file.Length;
    }
}

// Synthesise a tiny mono 16-bit PCM WAV (a 440 Hz tone) so the example needs
// no external asset. Real code would upload a File.OpenRead(...) stream.
static byte[] BuildToneWav(int sampleRate = 8000, int milliseconds = 250, double hz = 440)
{
    var sampleCount = sampleRate * milliseconds / 1000;
    var dataBytes = sampleCount * 2;
    using var buffer = new MemoryStream();
    using var w = new BinaryWriter(buffer);
    w.Write("RIFF"u8.ToArray());
    w.Write(36 + dataBytes);
    w.Write("WAVE"u8.ToArray());
    w.Write("fmt "u8.ToArray());
    w.Write(16);               // PCM header size
    w.Write((short)1);         // audio format: PCM
    w.Write((short)1);         // channels: mono
    w.Write(sampleRate);
    w.Write(sampleRate * 2);   // byte rate
    w.Write((short)2);         // block align
    w.Write((short)16);        // bits per sample
    w.Write("data"u8.ToArray());
    w.Write(dataBytes);
    for (var i = 0; i < sampleCount; i++)
    {
        w.Write((short)(Math.Sin(2 * Math.PI * hz * i / sampleRate) * 12000));
    }
    w.Flush();
    return buffer.ToArray();
}
