export const API_BASE = "http://localhost:5062";

export async function http<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(`${API_BASE}${path}`, {
    headers: { "Content-Type": "application/json", ...(init?.headers ?? {}) },
    ...init,
  });

  if (!res.ok) {
    // Try to read { error: "..."} from your API error handler
    let msg = `HTTP ${res.status}`;
    try {
      const text = await res.text();
      if (text) {
        const body = JSON.parse(text);
        if (body?.error) msg = body.error;
      }
    } catch {
      // ignore parse errors
    }
    throw new Error(msg);
  }

  // ✅ Handle 204 No Content
  if (res.status === 204) {
    return undefined as T;
  }

  // ✅ Handle empty body even if status isn't 204 (rare, but safe)
  const contentLength = res.headers.get("content-length");
  if (contentLength === "0") {
    return undefined as T;
  }

  const contentType = res.headers.get("content-type") ?? "";
  if (!contentType.includes("application/json")) {
    // If server returns plain text, read it (optional)
    const text = await res.text();
    return text as unknown as T;
  }

  const text = await res.text();
  if (!text) return undefined as T;

  return JSON.parse(text) as T;
}