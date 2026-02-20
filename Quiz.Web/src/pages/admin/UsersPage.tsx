import { useEffect, useState } from "react";
import SortHeader from "../../components/SortHeader";
import { createUser, deleteUser, disableUser, enableUser, listUsers, updateUser } from "../../api/usersApi";
import type { UpsertUserDto, UserListItemDto } from "../../types/dtos";

export default function UsersPage() {
  const [items, setItems] = useState<UserListItemDto[]>([]);
  const [total, setTotal] = useState(0);

  const [search, setSearch] = useState("");
  const [isDisabled, setIsDisabled] = useState<string>(""); // "", "true", "false"
  const [page, setPage] = useState(1);
  const [pageSize] = useState(20);

  const [sortBy, setSortBy] = useState<string>("createdAtUtc");
  const [sortDir, setSortDir] = useState<"asc" | "desc">("desc");

  const [err, setErr] = useState("");

  // modal state
  const [editing, setEditing] = useState<UserListItemDto | null>(null);
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");

  async function load() {
    setErr("");
    try {
      const res = await listUsers({
        search,
        isDisabled: isDisabled === "" ? undefined : isDisabled === "true",
        page,
        pageSize,
        sortBy,
        sortDir,
      });
      setItems(res.items);
      setTotal(res.total);
    } catch (e: any) {
      setErr(e?.message ?? "Failed to load users");
    }
  }

  useEffect(() => {
    load();
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [search, isDisabled, page, sortBy, sortDir]);

  function openCreate() {
    setEditing(null);
    setName("");
    setEmail("");
  }

  function openEdit(u: UserListItemDto) {
    setEditing(u);
    setName(u.name);
    setEmail(u.email);
  }

  async function save() {
    const dto: UpsertUserDto = { name: name.trim(), email: email.trim() };
    if (!dto.name || !dto.email) {
      setErr("Name and Email are required.");
      return;
    }

    setErr("");
    try {
      if (!editing) await createUser(dto);
      else await updateUser(editing.id, dto);
      openCreate();
      await load();
    } catch (e: any) {
      setErr(e?.message ?? "Save failed");
    }
  }

  async function toggleDisabled(u: UserListItemDto) {
    setErr("");
    try {
      if (u.isDisabled) await enableUser(u.id);
      else await disableUser(u.id);
      await load();
    } catch (e: any) {
      setErr(e?.message ?? "Update failed");
    }
  }

  async function remove(u: UserListItemDto) {
    if (!confirm(`Delete user "${u.email}"?`)) return;
    setErr("");
    try {
      await deleteUser(u.id);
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

      <div style={{ display: "flex", gap: 12, alignItems: "end", marginBottom: 12 }}>
        <div>
          <div style={{ fontSize: 12, opacity: 0.7 }}>Search</div>
          <input value={search} onChange={(e) => (setPage(1), setSearch(e.target.value))} />
        </div>

        <div>
          <div style={{ fontSize: 12, opacity: 0.7 }}>Disabled</div>
          <select value={isDisabled} onChange={(e) => (setPage(1), setIsDisabled(e.target.value))}>
            <option value="">All</option>
            <option value="false">Active</option>
            <option value="true">Disabled</option>
          </select>
        </div>

        <button onClick={openCreate}>New User</button>
      </div>

      {/* "Modal" area */}
      <div style={{ padding: 12, border: "1px solid #ddd", borderRadius: 8, marginBottom: 12 }}>
        <div style={{ fontWeight: 600, marginBottom: 8 }}>{editing ? "Edit user" : "Create user"}</div>
        <div style={{ display: "flex", gap: 12, flexWrap: "wrap" }}>
          <input placeholder="Name" value={name} onChange={(e) => setName(e.target.value)} />
          <input placeholder="Email" value={email} onChange={(e) => setEmail(e.target.value)} />
          <button onClick={save}>{editing ? "Save" : "Create"}</button>
          {editing && <button onClick={openCreate}>Cancel</button>}
        </div>
      </div>

      <table width="100%" cellPadding={8} style={{ borderCollapse: "collapse" }}>
        <thead>
          <tr style={{ borderBottom: "1px solid #ddd" }}>
            <SortHeader label="Name" sortKey="name" currentSortBy={sortBy} currentSortDir={sortDir} onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))} />
            <SortHeader label="Email" sortKey="email" currentSortBy={sortBy} currentSortDir={sortDir} onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))} />
            <SortHeader label="Disabled" sortKey="isDisabled" currentSortBy={sortBy} currentSortDir={sortDir} onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))} />
            <SortHeader label="Created" sortKey="createdAtUtc" currentSortBy={sortBy} currentSortDir={sortDir} onChange={(b, d) => (setPage(1), setSortBy(b), setSortDir(d))} />
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {items.map((u) => (
            <tr key={u.id} style={{ borderBottom: "1px solid #eee" }}>
              <td>{u.name}</td>
              <td>{u.email}</td>
              <td>{u.isDisabled ? "Yes" : "No"}</td>
              <td>{new Date(u.createdAtUtc).toLocaleString()}</td>
              <td style={{ display: "flex", gap: 8 }}>
                <button onClick={() => openEdit(u)}>Edit</button>
                <button onClick={() => toggleDisabled(u)}>{u.isDisabled ? "Enable" : "Disable"}</button>
                <button onClick={() => remove(u)}>Delete</button>
              </td>
            </tr>
          ))}
          {items.length === 0 && (
            <tr>
              <td colSpan={5} style={{ opacity: 0.7 }}>
                No users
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