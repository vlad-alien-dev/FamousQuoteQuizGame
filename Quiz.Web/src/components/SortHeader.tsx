export default function SortHeader(props: {
  label: string;
  sortKey: string;
  currentSortBy?: string;
  currentSortDir?: "asc" | "desc";
  onChange: (sortBy: string, sortDir: "asc" | "desc") => void;
}) {
  const active = props.currentSortBy === props.sortKey;
  const dir = active ? props.currentSortDir : undefined;

  function toggle() {
    if (!active) return props.onChange(props.sortKey, "asc");
    return props.onChange(props.sortKey, dir === "asc" ? "desc" : "asc");
  }

  return (
    <th onClick={toggle} style={{ cursor: "pointer", userSelect: "none" }}>
      {props.label} {active ? (dir === "asc" ? "▲" : "▼") : ""}
    </th>
  );
}