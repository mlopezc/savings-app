"use client";

import Link from "next/link";
import { useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import { AccountCard } from "@/components/AccountCard";
import { ApiError, apiFetch, type Account } from "@/lib/api";
import { clearToken, getToken } from "@/lib/auth";

export default function DashboardPage() {
  const router = useRouter();
  const [accounts, setAccounts] = useState<Account[]>([]);
  const [name, setName] = useState("");
  const [type, setType] = useState<"Checking" | "Savings">("Checking");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (!getToken()) {
      router.replace("/login");
      return;
    }

    void loadAccounts();
  }, [router]);

  async function loadAccounts() {
    setLoading(true);
    setError("");

    try {
      const response = await apiFetch<Account[]>("/accounts");
      setAccounts(response);
    } catch (caughtError) {
      setError(
        caughtError instanceof ApiError
          ? caughtError.message
          : "Unable to load accounts.",
      );
    } finally {
      setLoading(false);
    }
  }

  async function handleCreateAccount(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setSubmitting(true);
    setError("");

    try {
      await apiFetch<Account>("/accounts", {
        method: "POST",
        body: JSON.stringify({ name, type }),
      });

      setName("");
      setType("Checking");
      await loadAccounts();
    } catch (caughtError) {
      setError(
        caughtError instanceof ApiError
          ? caughtError.message
          : "Unable to create account.",
      );
    } finally {
      setSubmitting(false);
    }
  }

  function handleLogout() {
    clearToken();
    router.push("/login");
  }

  return (
    <main className="min-h-screen px-6 py-10">
      <div className="mx-auto max-w-6xl">
        <header className="flex flex-col gap-4 rounded-[2rem] bg-ink px-8 py-8 text-white shadow-card md:flex-row md:items-end md:justify-between">
          <div>
            <p className="text-sm font-bold uppercase tracking-[0.35em] text-teal-200">
              Overview
            </p>
            <h1 className="mt-4 text-4xl font-extrabold">Your accounts</h1>
            <p className="mt-3 max-w-2xl text-sm text-slate-300">
              Manage balances from transaction history instead of a stored
              summary field.
            </p>
          </div>
          <div className="flex gap-3">
            <Link
              href="/register"
              className="rounded-full border border-slate-500 px-5 py-3 text-sm font-semibold text-white"
            >
              New user
            </Link>
            <button
              type="button"
              onClick={handleLogout}
              className="rounded-full bg-white px-5 py-3 text-sm font-semibold text-ink"
            >
              Log out
            </button>
          </div>
        </header>

        <section className="mt-8 grid gap-8 lg:grid-cols-[1.7fr_1fr]">
          <div>
            {error ? (
              <p className="mb-4 rounded-2xl bg-amber-50 px-4 py-3 text-sm text-amber-800">
                {error}
              </p>
            ) : null}

            {loading ? (
              <p className="rounded-3xl bg-white px-6 py-12 text-center text-slate-500 shadow-card">
                Loading accounts...
              </p>
            ) : (
              <div className="grid gap-5 md:grid-cols-2">
                {accounts.map((account) => (
                  <AccountCard key={account.id} account={account} />
                ))}
                {accounts.length === 0 ? (
                  <p className="rounded-3xl bg-white px-6 py-12 text-center text-slate-500 shadow-card md:col-span-2">
                    No accounts yet.
                  </p>
                ) : null}
              </div>
            )}
          </div>

          <aside className="rounded-[2rem] border border-slate-200 bg-white p-6 shadow-card">
            <p className="text-sm font-bold uppercase tracking-[0.3em] text-ember">
              Create account
            </p>
            <h2 className="mt-3 text-2xl font-bold text-slate-950">
              Add a new wallet
            </h2>
            <form onSubmit={handleCreateAccount} className="mt-6 space-y-4">
              <div>
                <label className="mb-2 block text-sm font-semibold text-slate-700">
                  Account name
                </label>
                <input
                  value={name}
                  onChange={(event) => setName(event.target.value)}
                  required
                  className="w-full rounded-2xl border border-slate-300 px-4 py-3"
                  placeholder="Vacation fund"
                />
              </div>

              <div>
                <label className="mb-2 block text-sm font-semibold text-slate-700">
                  Type
                </label>
                <select
                  value={type}
                  onChange={(event) =>
                    setType(event.target.value as "Checking" | "Savings")
                  }
                  className="w-full rounded-2xl border border-slate-300 px-4 py-3"
                >
                  <option value="Checking">Checking</option>
                  <option value="Savings">Savings</option>
                </select>
              </div>

              <button
                type="submit"
                disabled={submitting}
                className="w-full rounded-2xl bg-lake px-4 py-3 font-semibold text-white disabled:cursor-not-allowed disabled:opacity-60"
              >
                {submitting ? "Creating..." : "Create account"}
              </button>
            </form>
          </aside>
        </section>
      </div>
    </main>
  );
}
