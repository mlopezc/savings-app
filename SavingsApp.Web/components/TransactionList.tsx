"use client";

import type { PagedTransactions } from "@/lib/api";

type TransactionListProps = {
  data: PagedTransactions;
  loading?: boolean;
  onPageChange: (page: number) => void;
};

export function TransactionList({
  data,
  loading = false,
  onPageChange,
}: TransactionListProps) {
  const totalPages = Math.max(1, Math.ceil(data.totalCount / data.pageSize));

  return (
    <section className="rounded-3xl border border-slate-200 bg-white p-6 shadow-card">
      <div className="flex items-center justify-between gap-3">
        <div>
          <h2 className="text-xl font-bold text-slate-900">Transactions</h2>
          <p className="text-sm text-slate-500">
            Page {data.page} of {totalPages}
          </p>
        </div>
        <div className="flex gap-2">
          <button
            type="button"
            onClick={() => onPageChange(data.page - 1)}
            disabled={loading || data.page === 1}
            className="rounded-full border border-slate-300 px-4 py-2 text-sm font-semibold text-slate-700 disabled:cursor-not-allowed disabled:opacity-50"
          >
            Previous
          </button>
          <button
            type="button"
            onClick={() => onPageChange(data.page + 1)}
            disabled={loading || data.page >= totalPages}
            className="rounded-full bg-ink px-4 py-2 text-sm font-semibold text-white disabled:cursor-not-allowed disabled:opacity-50"
          >
            Next
          </button>
        </div>
      </div>

      <div className="mt-6 space-y-3">
        {data.items.length === 0 ? (
          <p className="rounded-2xl bg-slate-50 px-4 py-5 text-sm text-slate-500">
            No transactions yet.
          </p>
        ) : (
          data.items.map((transaction) => {
            const isDeposit = transaction.amount >= 0;

            return (
              <article
                key={transaction.id}
                className="flex flex-col gap-3 rounded-2xl border border-slate-200 px-4 py-4 sm:flex-row sm:items-center sm:justify-between"
              >
                <div>
                  <p className="font-semibold text-slate-900">
                    {transaction.description}
                  </p>
                  <p className="text-sm text-slate-500">
                    {transaction.type} •{" "}
                    {new Date(transaction.createdAtUtc).toLocaleString()}
                  </p>
                </div>
                <p
                  className={`text-lg font-bold ${
                    isDeposit ? "text-lake" : "text-amber-700"
                  }`}
                >
                  {isDeposit ? "+" : "-"}${Math.abs(transaction.amount).toFixed(2)}
                </p>
              </article>
            );
          })
        )}
      </div>
    </section>
  );
}
