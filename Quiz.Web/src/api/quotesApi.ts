import { http } from "./client";
import type { PagedResult, QuoteListItemDto, UpsertQuoteDto } from "../types/dtos";

export type QuotesQuery = {
  author?: string;
  text?: string;
  sortBy?: string;
  sortDir?: "asc" | "desc";
  page?: number;
  pageSize?: number;
};

function qs(q: Record<string, any>) {
  const p = new URLSearchParams();
  for (const [k, v] of Object.entries(q)) {
    if (v === undefined || v === null || v === "") continue;
    p.set(k, String(v));
  }
  const s = p.toString();
  return s ? `?${s}` : "";
}

export async function listQuotes(q: QuotesQuery) {
  return await http<PagedResult<QuoteListItemDto>>(`/api/quotes${qs(q)}`);
}

export async function createQuote(dto: UpsertQuoteDto) {
  return await http<QuoteListItemDto>(`/api/quotes`, { method: "POST", body: JSON.stringify(dto) });
}

export async function updateQuote(id: number, dto: UpsertQuoteDto) {
  return await http<void>(`/api/quotes/${id}`, { method: "PUT", body: JSON.stringify(dto) });
}

export async function deleteQuote(id: number) {
  return await http<void>(`/api/quotes/${id}`, { method: "DELETE" });
}