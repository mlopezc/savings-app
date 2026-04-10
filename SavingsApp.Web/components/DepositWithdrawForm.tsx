"use client";

import { useState } from "react";
import { ApiError, apiFetch, type Account } from "@/lib/api";

type DepositWithdrawFormProps = {
  accountId: string;
  onComplete: (account: Account) => void;
};

export function DepositWithdrawForm({
  accountId,
  onComplete,
}: DepositWithdrawFormProps) {
  const [mode, setMode] = useState<"deposit" | "withdraw">("deposit");
  const [amount, setAmount] = useState("");
  const [description, setDescription] = useState("");
  const [error, setError] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    setSubmitting(true);

    try {
      const account = await apiFetch<Account>(`/accounts/${accountId}/${mode}`, {
        method: "POST",
        body: JSON.stringify({
          amount: Number(amount),
          description,
        }),
      });

      setAmount("");
      setDescription("");
      onComplete(account);
    } catch (caughtError) {
      const message =
        caughtError instanceof ApiError
          ? caughtError.message
          : "Something went wrong.";
      setError(message);
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <section className="rounded-3xl border border-slate-200 bg-white p-6 shadow-card">
      <div className="flex flex-wrap gap-2">
        {(["deposit", "withdraw"] as const).map((option) => (
          <button
            key={option}
            type="button"
            onClick={() => setMode(option)}
            className={`rounded-full px-4 py-2 text-sm font-semibold transition ${
              mode === option
                ? "bg-ink text-white"
                : "bg-slate-100 text-slate-600"
            }`}
          >
            {option === "deposit" ? "Deposit" : "Withdraw"}
          </button>
        ))}
      </div>

      <form onSubmit={handleSubmit} className="mt-6 space-y-4">
        <div>
          <label className="mb-2 block text-sm font-semibold text-slate-700">
            Amount
          </label>
          <input
            value={amount}
            onChange={(event) => setAmount(event.target.value)}
            type="number"
            min="0.01"
            step="0.01"
            required
            className="w-full rounded-2xl border border-slate-300 bg-white px-4 py-3"
          />
        </div>

        <div>
          <label className="mb-2 block text-sm font-semibold text-slate-700">
            Description
          </label>
          <input
            value={description}
            onChange={(event) => setDescription(event.target.value)}
            type="text"
            className="w-full rounded-2xl border border-slate-300 bg-white px-4 py-3"
            placeholder={mode === "deposit" ? "Paycheck" : "Groceries"}
          />
        </div>

        {error ? (
          <p className="rounded-2xl bg-amber-50 px-4 py-3 text-sm text-amber-800">
            {error}
          </p>
        ) : null}

        <button
          type="submit"
          disabled={submitting}
          className="w-full rounded-2xl bg-lake px-4 py-3 font-semibold text-white disabled:cursor-not-allowed disabled:opacity-60"
        >
          {submitting
            ? "Saving..."
            : mode === "deposit"
              ? "Add funds"
              : "Withdraw funds"}
        </button>
      </form>
    </section>
  );
}
