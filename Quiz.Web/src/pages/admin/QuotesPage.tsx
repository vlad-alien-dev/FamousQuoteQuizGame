import { useEffect, useState } from "react";
import SortHeader from "../../components/SortHeader";
import { createQuote, deleteQuote, listQuotes, updateQuote } from "../../api/quotesApi";
import type { QuoteListItemDto, UpsertQuoteDto } from "../../types/dtos";

export default function QuotesPage() {
  const [items, setItems] = useState<QuoteListItemDto[]>([]);
  const [total, setTotal] = useState(0);

  const [author, setAuthor] = useState("");
  const [text, setText] = useState("");

  const [page, setPage] = useState(1);
  const [pageSize] = useState(20);

  const [sortBy, setSortBy] = useState<string>("createdAtUtc");
  const [sortDir, setSortDir] = useState<"asc" | "desc">("desc");

  const [err, setErr] = useState("");

  const [editing, setEditing] = useState<QuoteListItemDto | null>(null);
  const [formText, setFormText] = useState("");
  const [formAuthor, setFormAuthor] = useState("");

  async function load() {
    setErr("");
    try {
      const res = await listQuotes({ author, text, page, pageSize, sortBy, sortDir });
      setItems(res.items);
      setTotal(res.total);
    } catch (e: any) {
      setErr(e?.message ?? "Failed to load quotes");
    }
  }

  useEffect(() => {
    load();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [author, text, page, sortBy, sortDir]);

  function openCreate() {
    setEditing(null);
    setFormText("");
    setFormAuthor("");
  }

  function openEdit(q: QuoteListItemDto) {
    setEditing(q);
    setFormText(q.text);
    setFormAuthor(q.authorName);
  }

  async function save() {
    const dto: UpsertQuoteDto = { text: formText.trim(), authorName: formAuthor.trim() };
    if (!dto.text || !dto.authorName) {
      setErr("Text and AuthorName are required.");
      return;
    }

    setErr("");
    try {
      if (!editing) await createQuote(dto);
      else await updateQuote(editing.id, dto);
      openCreate();
      await load();
    } catch (e: any) {
      setErr(e?.message ?? "Save failed");
    }
  }

  async function remove(q: QuoteListItemDto) {
    if (!confirm(`Delete quote #${q.id}?`)) return;
    setErr("");
    try {
      await deleteQuote(q.id);
      await load();
    } catch (e: any) {
      setErr(e?.message ?? "Delete failed");
    }
  }

  const totalPages = Math.max(1, Math.ceil(total / pageSize));

  return (
    <div>
      {err && (
        <div style={{ padding: 10, border: "1px solid #f99", background: "#fff5f5", marginBottom: 12 }}>
          {err}
        </div>
      )}

      <div style={{ display: "flex", gap: 12, alignItems: "end", marginBottom: 12, flexWrap: "wrap" }}>
        <div>
          <div style={{ fontSize: 12, opacity: 0.7 }}>Author filter</div>
          <input value={author} onChange={(e) => (setPage(1), setAuthor(e.target.value))} />
        </div>

        <div>
          <div style={{ fontSize: 12, opacity: 0.7 }}>Text filter</div>
          <input value={text} onChange={(e) => (setPage(1), setText(e.target.value))} />
        </div>

        <button onClick={openCreate}>New Quote</button>
      </div>

      <div style={{ padding: 12, border: "1px solid #ddd", borderRadius: 8, marginBottom: 12 }}>
        <div style={{ fontWeight: 600, marginBottom: 8 }}>{editing ? "Edit quote" : "Create quote"}</div>
        <div style={{ display: "flex", gap: 12, flexWrap: "wrap" }}>
          <input
            style={{ flex: 1, minWidth: 260 }}
            placeholder="Quote text"
            value={formText}
            onChange={(e) => setFormText(e.target.value)}
          />
          <input
            placeholder="Author name"
            value={formAuthor}
            onChange={(e) => setFormAuthor(e.target.value)}
          />
          <button onClick={save}>{editing ? "Save" : "Create"}</button>
          {editing && <button onClick={openCreate}>Cancel</button>}
        </div>
      </div>

      <table width="100%" cellPadding={8} style={{ borderCollapse: "collapse" }}>
        <thead>
          <tr style={{ borderBottom: "1px solid #ddd" }}>
            <SortHeader
              label="Id"
              sortKey="id"
              currentSortBy={sortBy}
              currentSortDir={sortDir}
              onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))}
            />
            <th>Text</th>
            <SortHeader
              label="Author"
              sortKey="authorName"
              currentSortBy={sortBy}
              currentSortDir={sortDir}
              onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))}
            />
            <SortHeader
              label="Created"
              sortKey="createdAtUtc"
              currentSortBy={sortBy}
              currentSortDir={sortDir}
              onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))}
            />
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {items.map((q) => (
            <tr key={q.id} style={{ borderBottom: "1px solid #eee" }}>
              <td>{q.id}</td>
              <td style={{ maxWidth: 520, whiteSpace: "nowrap", overflow: "hidden", textOverflow: "ellipsis" }}>
                {q.text}
              </td>
              <td>{q.authorName}</td>
              <td>{new Date(q.createdAtUtc).toLocaleString()}</td>
              <td style={{ display: "flex", gap: 8 }}>
                <button onClick={() => openEdit(q)}>Edit</button>
                <button onClick={() => remove(q)}>Delete</button>
              </td>
            </tr>
          ))}
          {items.length === 0 && (
            <tr>
              <td colSpan={5} style={{ opacity: 0.7 }}>
                No quotes
              </td>
            </tr>
          )}
        </tbody>
      </table>

      <div style={{ display: "flex", gap: 12, alignItems: "center", marginTop: 12 }}>
        <button disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
          Prev
        </button>
        <div>
          Page {page} / {totalPages} (total {total})
        </div>
        <button disabled={page >= totalPages} onClick={() => setPage((p) => p + 1)}>
          Next
        </button>
      </div>
    </div>
  );
}