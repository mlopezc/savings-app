import { getToken } from "@/lib/auth";

const API_BASE_URL =
  process.env.NEXT_PUBLIC_API_BASE_URL ?? "http://localhost:5000";

export class ApiError extends Error {
  status: number;

  constructor(message: string, status: number) {
    super(message);
    this.name = "ApiError";
    this.status = status;
  }
}

type RequestOptions = RequestInit & {
  skipAuth?: boolean;
};

export type Account = {
  id: string;
  name: string;
  type: "Checking" | "Savings";
  currency: string;
  balance: number;
};

export type Transaction = {
  id: string;
  type: string;
  amount: number;
  description: string;
  createdAtUtc: string;
};

export type PagedTransactions = {
  items: Transaction[];
  page: number;
  pageSize: number;
  totalCount: number;
};

export type AuthResponse = {
  token: string;
  email: string;
};

export async function apiFetch<T>(
  path: string,
  options: RequestOptions = {},
): Promise<T> {
  const token = getToken();
  const headers = new Headers(options.headers);

  headers.set("Content-Type", "application/json");

  if (!options.skipAuth && token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    headers,
  });

  if (!response.ok) {
    const payload = (await response.json().catch(() => null)) as
      | { detail?: string; title?: string }
      | null;

    throw new ApiError(
      payload?.detail ?? payload?.title ?? "Request failed.",
      response.status,
    );
  }

  if (response.status === 204) {
    return undefined as T;
  }

  return (await response.json()) as T;
}
