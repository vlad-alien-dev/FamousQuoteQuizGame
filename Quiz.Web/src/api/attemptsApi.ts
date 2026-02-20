import { http } from "./client";
import type { AttemptListItemDto, PagedResult } from "../types/dtos";

export type AttemptsQuery = {
  userId?: string;
  quoteId?: number;
  mode?: string | number;
  isCorrect?: boolean;
  fromUtc?: string;
  toUtc?: string;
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

export async function listAttempts(q: AttemptsQuery) {
  return await http<PagedResult<AttemptListItemDto>>(`/api/attempts${qs(q)}`);
}