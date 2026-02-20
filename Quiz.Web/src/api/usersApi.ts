import { http } from "./client";
import type { PagedResult, UpsertUserDto, UserListItemDto } from "../types/dtos";

export type UsersQuery = {
  search?: string;
  isDisabled?: boolean;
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

export async function listUsers(q: UsersQuery) {
  return await http<PagedResult<UserListItemDto>>(`/api/users${qs(q)}`);
}

export async function createUser(dto: UpsertUserDto) {
  return await http<UserListItemDto>(`/api/users`, { method: "POST", body: JSON.stringify(dto) });
}

export async function updateUser(id: string, dto: UpsertUserDto) {
  return await http<void>(`/api/users/${id}`, { method: "PUT", body: JSON.stringify(dto) });
}

export async function disableUser(id: string) {
  return await http<void>(`/api/users/${id}/disable`, { method: "PATCH" });
}

export async function enableUser(id: string) {
  return await http<void>(`/api/users/${id}/enable`, { method: "PATCH" });
}

export async function deleteUser(id: string) {
  return await http<void>(`/api/users/${id}`, { method: "DELETE" });
}