"use client";

import Link from "next/link";
import type { Account } from "@/lib/api";

type AccountCardProps = {
  account: Account;
};

export function AccountCard({ account }: AccountCardProps) {
  return (
    <Link
      href={`/accounts/${account.id}`}
      className="rounded-3xl border border-slate-200 bg-white p-6 shadow-card transition hover:-translate-y-1 hover:border-lake"
    >
      <div className="flex items-start justify-between gap-4">
        <div>
          <p className="text-xs font-bold uppercase tracking-[0.3em] text-slate-500">
            {account.type}
          </p>
          <h2 className="mt-3 text-xl font-bold text-slate-900">
            {account.name}
          </h2>
        </div>
        <span className="rounded-full bg-mist px-3 py-1 text-xs font-semibold text-lake">
          {account.currency}
        </span>
      </div>
      <p className="mt-8 text-3xl font-extrabold text-slate-950">
        ${account.balance.toFixed(2)}
      </p>
    </Link>
  );
}
