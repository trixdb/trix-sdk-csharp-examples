# Idempotency, Custom Headers & a Custom HTTP Handler

Shape every outgoing request through two `TrixClientOptions` knobs, and see what
the SDK already does for you.

## Concepts Covered

- **`CustomHeaders`** — extra headers on every request (tenant ids, trace tags)
- **`HttpHandler`** — supply your own `HttpMessageHandler` (a `DelegatingHandler`
  here) to observe or extend the pipeline
- **Automatic idempotency** — mutating requests carry a stable `Idempotency-Key`
- **Header safety rail** — `CustomHeaders` may not override protected headers

## The idempotency guarantee

Every **mutating** request (`POST` / `PUT` / `PATCH` / `DELETE`) is sent with a
single `Idempotency-Key` that the SDK **reuses across its entire retry
sequence**. If a write commits server-side but the response is lost to a `5xx`
or a timeout, the retry presents the same key and the server de-duplicates it —
so you never create the row twice. **Reads (`GET`) carry no key**; they are
naturally safe to repeat.

The `HeaderTapHandler` in this example prints the outgoing headers so you can
watch the key appear on the `POST`/`DELETE` and stay absent on the `GET`:

```
→ GET  /v1/memories?limit=1
    Idempotency-Key : (absent)
→ POST /v1/memories
    Idempotency-Key : 7f3c1e9a-...
```

## Protected headers

`Authorization`, `Host`, `Content-Length`, `Transfer-Encoding`, and other
transport-critical headers are managed by the SDK. Passing one via
`CustomHeaders` throws `ArgumentException` from `TrixClientOptions.Validate()`.

## Run

```bash
cd examples/14-IdempotencyAndHeaders && dotnet run
```

Requires `TRIX_API_KEY` (and optionally `TRIX_BASE_URL`).
