"use client";

import Link from "next/link";
import { useParams, useRouter } from "next/navigation";
import { useEffect, useState } from "react";
import { DepositWithdrawForm } from "@/components/DepositWithdrawForm";
import { TransactionList } from "@/components/TransactionList";
import {
  ApiError,
  apiFetch,
  type Account,
  type PagedTransactions,
} from "@/lib/api";
import { getToken } from "@/lib/auth";

const pageSize = 5;

export default function AccountDetailPage() {
  const params = useParams<{ id: string }>();
  const router = useRouter();
  const [account, setAccount] = useState<Account | null>(null);
  const [transactions, setTransactions] = useState<PagedTransactions>({
    items: [],
    page: 1,
    pageSize,
    totalCount: 0,
  });
  const [page, setPage] = useState(1);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [transactionsLoading, setTransactionsLoading] = useState(false);

  useEffect(() => {
    if (!getToken()) {
      router.replace("/login");
      return;
    }

    void loadAccount();
  }, [router, params.id]);

  useEffect(() => {
    if (!getToken()) {
      return;
    }

    void loadTransactions(page);
  }, [page, params.id]);

  async function loadAccount() {
    setLoading(true);
    setError("");

    try {
      const response = await apiFetch<Account>(`/accounts/${params.id}`);
      setAccount(response);
    } catch (caughtError) {
      setError(
        caughtError instanceof ApiError
          ? caughtError.message
          : "Unable to load account.",
      );
    } finally {
      setLoading(false);
    }
  }

  async function loadTransactions(nextPage: number) {
    setTransactionsLoading(true);
    setError("");

    try {
      const response = await apiFetch<PagedTransactions>(
        `/accounts/${params.id}/transactions?page=${nextPage}&pageSize=${pageSize}`,
      );
      setTransactions(response);
    } catch (caughtError) {
      setError(
        caughtError instanceof ApiError
          ? caughtError.message
          : "Unable to load transactions.",
      );
    } finally {
      setTransactionsLoading(false);
    }
  }

  async function handleAccountUpdated(nextAccount: Account) {
    setAccount(nextAccount);
    if (page === 1) {
      await loadTransactions(1);
      return;
    }

    setPage(1);
  }

  return (
    <main className="min-h-screen px-6 py-10">
      <div className="mx-auto max-w-5xl">
        <Link
          href="/dashboard"
          className="text-sm font-semibold text-lake transition hover:text-ink"
        >
          Back to dashboard
        </Link>

        {error ? (
          <p className="mt-4 rounded-2xl bg-amber-50 px-4 py-3 text-sm text-amber-800">
            {error}
          </p>
        ) : null}

        {loading || !account ? (
          <p className="mt-6 rounded-3xl bg-white px-6 py-12 text-center text-slate-500 shadow-card">
            Loading account...
          </p>
        ) : (
          <div className="mt-6 grid gap-8 lg:grid-cols-[1.1fr_0.9fr]">
            <section className="rounded-[2rem] bg-ink p-8 text-white shadow-card">
              <p className="text-sm font-bold uppercase tracking-[0.35em] text-teal-200">
                {account.type}
              </p>
              <h1 className="mt-4 text-4xl font-extrabold">{account.name}</h1>
              <p className="mt-8 text-sm text-slate-300">Current balance</p>
              <p className="mt-3 text-5xl font-extrabold">
                ${account.balance.toFixed(2)}
              </p>
              <p className="mt-3 text-sm text-slate-400">
                Currency: {account.currency}
              </p>
            </section>

            <DepositWithdrawForm
              accountId={params.id}
              onComplete={handleAccountUpdated}
            />
          </div>
        )}

        <div className="mt-8">
          <TransactionList
            data={transactions}
            loading={transactionsLoading}
            onPageChange={setPage}
          />
        </div>
      </div>
    </main>
  );
}
