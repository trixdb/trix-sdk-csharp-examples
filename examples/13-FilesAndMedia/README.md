# Files & Media

Upload images and audio as first-class memories over multipart requests, then
download the original bytes back.

## Concepts Covered

- **Image upload** — `CreateFromImageAsync(bytes | stream, fileName, contentType, CreateImageMemoryRequest?)`
- **Audio upload** — `CreateFromAudioAsync(stream, fileName, contentType, metadata?)`
- **Binary download (byte[])** — `GetImageBytesAsync(id)` buffers the whole payload
- **Binary download (Stream)** — `GetImageAsync(id)` / `GetAudioAsync(id)` stream it

## byte[] vs. Stream

Images have a `GetImageBytesAsync` convenience that returns the whole payload.
Audio exposes only `GetAudioAsync` (a `Stream`), so drain it yourself:

```csharp
using var download = await client.Memories.GetAudioAsync(id);
using var buffer = new MemoryStream();
await download.CopyToAsync(buffer);
```

Prefer the streaming form for large media — it copies straight to disk without
holding the whole file in memory.

## Transcription

Uploading audio stores it; transcription runs separately. After upload, call
`client.Memories.TranscribeAsync(id, new TranscribeRequest { ... })` for speaker
diarization, entity detection, chapters, and so on, then
`GetTranscriptAsync(id)` to read the result.

## Note

The example synthesises a 1x1 PNG and a short WAV tone in memory so it needs no
external files. In real code you would `File.OpenRead("photo.jpg")` and pass the
stream straight to `CreateFromImageAsync`.

## Run

```bash
cd examples/13-FilesAndMedia && dotnet run
```

Requires `TRIX_API_KEY` (and optionally `TRIX_BASE_URL`).
