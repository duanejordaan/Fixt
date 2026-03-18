'use client';

import { useEffect, useState, useCallback } from 'react';
import { toast } from 'sonner';
import { api } from '@/lib/api';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card';
import { Badge } from '@/components/ui/badge';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import { Label } from '@/components/ui/label';
import {
  Wallet as WalletIcon,
  ArrowUpRight,
  ArrowDownLeft,
  Clock,
  CheckCircle,
  XCircle,
  TrendingUp,
  Banknote,
  AlertCircle,
  Loader2,
} from 'lucide-react';
import type { Wallet, WalletTransaction, PayoutSummary } from '@/types';
import { TransactionType, WithdrawalStatus, WithdrawalMethod } from '@/types';

const transactionIcons: Record<string, React.ElementType> = {
  [TransactionType.WalletCredit]: ArrowDownLeft,
  [TransactionType.Withdrawal]: ArrowUpRight,
  [TransactionType.SubcontractorPayment]: ArrowUpRight,
  [TransactionType.EscrowRelease]: ArrowDownLeft,
};

const withdrawalStatusColors: Record<string, string> = {
  [WithdrawalStatus.Pending]: 'bg-yellow-100 text-yellow-700',
  [WithdrawalStatus.Processing]: 'bg-blue-100 text-blue-700',
  [WithdrawalStatus.Completed]: 'bg-green-100 text-green-700',
  [WithdrawalStatus.Failed]: 'bg-red-100 text-red-700',
  [WithdrawalStatus.Cancelled]: 'bg-gray-100 text-gray-700',
};

function generateIdempotencyKey() {
  return `${Date.now()}-${Math.random().toString(36).slice(2, 11)}`;
}

export default function WalletPage() {
  const [wallet, setWallet] = useState<Wallet | null>(null);
  const [transactions, setTransactions] = useState<WalletTransaction[]>([]);
  const [withdrawals, setWithdrawals] = useState<PayoutSummary[]>([]);
  const [loading, setLoading] = useState(true);
  const [actionLoading, setActionLoading] = useState(false);

  // Withdrawal form state
  const [isWithdrawOpen, setIsWithdrawOpen] = useState(false);
  const [withdrawAmount, setWithdrawAmount] = useState('');
  const [withdrawMethod, setWithdrawMethod] = useState<WithdrawalMethod>(WithdrawalMethod.BankEFT);
  const [bankName, setBankName] = useState('');
  const [bankAccountNumber, setBankAccountNumber] = useState('');
  const [bankBranchCode, setBankBranchCode] = useState('');
  const [bankAccountHolderName, setBankAccountHolderName] = useState('');
  const [eWalletNumber, setEWalletNumber] = useState('');

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [walletData, txData, wdData] = await Promise.all([
        api.getWallet().catch(() => null),
        api.getWalletTransactions({ page: 1, pageSize: 50 }).catch(() => null),
        api.getWithdrawals().catch(() => null),
      ]);
      if (walletData) setWallet(walletData);
      if (txData) setTransactions(txData.items);
      if (wdData) setWithdrawals(wdData);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleWithdraw = async () => {
    const amount = Number(withdrawAmount);
    if (!amount || amount < 100) {
      toast.error('Minimum withdrawal amount is R100');
      return;
    }
    if (wallet && amount > wallet.availableBalance) {
      toast.error('Insufficient balance');
      return;
    }

    setActionLoading(true);
    try {
      await api.requestWithdrawal({
        idempotencyKey: generateIdempotencyKey(),
        amount,
        method: withdrawMethod,
        ...(withdrawMethod === WithdrawalMethod.EWallet
          ? { eWalletNumber }
          : {
              bankName,
              bankAccountNumber,
              bankBranchCode,
              bankAccountHolderName,
            }),
      });
      toast.success('Withdrawal request submitted');
      setIsWithdrawOpen(false);
      setWithdrawAmount('');
      setBankName('');
      setBankAccountNumber('');
      setBankBranchCode('');
      setBankAccountHolderName('');
      setEWalletNumber('');
      await loadData();
    } catch {
      toast.error('Failed to submit withdrawal request');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCancelWithdrawal = async (payoutId: string) => {
    try {
      await api.cancelWithdrawal(payoutId);
      toast.success('Withdrawal cancelled');
      await loadData();
    } catch {
      toast.error('Failed to cancel withdrawal');
    }
  };

  const formatDate = (dateString: string) =>
    new Date(dateString).toLocaleDateString('en-ZA', {
      day: 'numeric',
      month: 'short',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });

  const formatCurrency = (amount: number) => {
    const isNegative = amount < 0;
    const formatted = `R ${Math.abs(amount).toLocaleString()}`;
    return isNegative ? `-${formatted}` : formatted;
  };

  if (loading) {
    return (
      <div className="flex min-h-[60vh] items-center justify-center">
        <Loader2 className="h-8 w-8 animate-spin text-blue-600" />
      </div>
    );
  }

  if (!wallet) {
    return (
      <div className="flex flex-col items-center justify-center py-16">
        <WalletIcon className="h-16 w-16 text-gray-300" />
        <h2 className="mt-4 text-xl font-semibold text-gray-900">Wallet Not Available</h2>
        <p className="mt-2 text-gray-500">
          Your wallet will be created when you set up your tradie profile.
        </p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
        <div>
          <h2 className="text-2xl font-bold text-gray-900">Wallet</h2>
          <p className="text-gray-600">Manage your earnings and withdrawals</p>
        </div>
        <Dialog open={isWithdrawOpen} onOpenChange={setIsWithdrawOpen}>
          <DialogTrigger asChild>
            <Button disabled={wallet.isFrozen || wallet.availableBalance < 100}>
              <Banknote className="mr-2 h-4 w-4" />
              Withdraw Funds
            </Button>
          </DialogTrigger>
          <DialogContent>
            <DialogHeader>
              <DialogTitle>Withdraw Funds</DialogTitle>
              <DialogDescription>
                Transfer funds from your wallet to your bank account or eWallet.
              </DialogDescription>
            </DialogHeader>
            <div className="max-h-[70vh] space-y-4 overflow-y-auto py-4">
              <div className="rounded-lg bg-blue-50 p-4">
                <p className="text-sm text-blue-600">Available Balance</p>
                <p className="text-2xl font-bold text-blue-900">
                  R {wallet.availableBalance.toLocaleString()}
                </p>
              </div>

              <div className="space-y-2">
                <Label htmlFor="amount">Amount to Withdraw</Label>
                <div className="relative">
                  <span className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-500">R</span>
                  <Input
                    id="amount"
                    type="number"
                    placeholder="0.00"
                    min={100}
                    max={wallet.availableBalance}
                    value={withdrawAmount}
                    onChange={(e) => setWithdrawAmount(e.target.value)}
                    className="pl-8"
                  />
                </div>
                <p className="text-xs text-gray-500">Minimum: R100</p>
              </div>

              <div className="space-y-2">
                <Label>Withdrawal Method</Label>
                <div className="grid grid-cols-3 gap-2">
                  {[
                    { value: WithdrawalMethod.BankEFT, label: 'Bank EFT', sub: '1-2 days' },
                    { value: WithdrawalMethod.InstantEFT, label: 'Instant EFT', sub: 'Within hours' },
                    { value: WithdrawalMethod.EWallet, label: 'eWallet', sub: 'Instant' },
                  ].map((m) => (
                    <Button
                      key={m.value}
                      type="button"
                      variant={withdrawMethod === m.value ? 'default' : 'outline'}
                      className="h-auto flex-col p-3"
                      onClick={() => setWithdrawMethod(m.value)}
                    >
                      <span className="text-xs font-medium">{m.label}</span>
                      <span className="text-[10px] opacity-70">{m.sub}</span>
                    </Button>
                  ))}
                </div>
              </div>

              {withdrawMethod === WithdrawalMethod.EWallet ? (
                <div className="space-y-2">
                  <Label htmlFor="ewallet">eWallet Phone Number</Label>
                  <Input
                    id="ewallet"
                    placeholder="e.g. 0821234567"
                    value={eWalletNumber}
                    onChange={(e) => setEWalletNumber(e.target.value)}
                  />
                </div>
              ) : (
                <div className="space-y-3">
                  <div className="space-y-2">
                    <Label htmlFor="bank-name">Bank Name</Label>
                    <Input
                      id="bank-name"
                      placeholder="e.g. FNB, Standard Bank, Absa"
                      value={bankName}
                      onChange={(e) => setBankName(e.target.value)}
                    />
                  </div>
                  <div className="space-y-2">
                    <Label htmlFor="account-holder">Account Holder Name</Label>
                    <Input
                      id="account-holder"
                      placeholder="Full name on bank account"
                      value={bankAccountHolderName}
                      onChange={(e) => setBankAccountHolderName(e.target.value)}
                    />
                  </div>
                  <div className="grid grid-cols-2 gap-3">
                    <div className="space-y-2">
                      <Label htmlFor="account-number">Account Number</Label>
                      <Input
                        id="account-number"
                        placeholder="Account number"
                        value={bankAccountNumber}
                        onChange={(e) => setBankAccountNumber(e.target.value)}
                      />
                    </div>
                    <div className="space-y-2">
                      <Label htmlFor="branch-code">Branch Code</Label>
                      <Input
                        id="branch-code"
                        placeholder="e.g. 250655"
                        value={bankBranchCode}
                        onChange={(e) => setBankBranchCode(e.target.value)}
                      />
                    </div>
                  </div>
                </div>
              )}

              <div className="rounded-lg border border-yellow-200 bg-yellow-50 p-3">
                <div className="flex gap-2">
                  <AlertCircle className="h-5 w-5 shrink-0 text-yellow-600" />
                  <div className="text-sm">
                    <p className="font-medium text-yellow-800">Withdrawal Fee</p>
                    <p className="text-yellow-600">
                      A small processing fee applies to all withdrawals.
                    </p>
                  </div>
                </div>
              </div>

              <Button
                className="w-full"
                disabled={
                  actionLoading ||
                  !withdrawAmount ||
                  Number(withdrawAmount) < 100 ||
                  (withdrawMethod === WithdrawalMethod.EWallet
                    ? !eWalletNumber
                    : !bankName || !bankAccountNumber)
                }
                onClick={handleWithdraw}
              >
                {actionLoading ? (
                  <Loader2 className="mr-2 h-4 w-4 animate-spin" />
                ) : null}
                Confirm Withdrawal
              </Button>
            </div>
          </DialogContent>
        </Dialog>
      </div>

      {/* Frozen Warning */}
      {wallet.isFrozen && (
        <Card className="border-red-200 bg-red-50">
          <CardContent className="flex items-center gap-3 p-4">
            <AlertCircle className="h-5 w-5 shrink-0 text-red-600" />
            <div>
              <p className="font-medium text-red-800">Wallet Frozen</p>
              <p className="text-sm text-red-600">
                {wallet.freezeReason || 'Your wallet has been frozen. Contact support for assistance.'}
              </p>
            </div>
          </CardContent>
        </Card>
      )}

      {/* Balance Cards */}
      <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
        <Card className="bg-gradient-to-br from-blue-600 to-blue-500 text-white">
          <CardContent className="p-6">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-white/20">
                <WalletIcon className="h-6 w-6 text-white" />
              </div>
              <div className="min-w-0">
                <p className="text-sm text-blue-100">Available Balance</p>
                <p className="text-2xl font-bold">
                  R {wallet.availableBalance.toLocaleString()}
                </p>
              </div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-yellow-100">
                <Clock className="h-6 w-6 text-yellow-600" />
              </div>
              <div className="min-w-0">
                <p className="text-sm text-gray-500">Pending</p>
                <p className="text-2xl font-bold text-gray-900">
                  R {wallet.pendingBalance.toLocaleString()}
                </p>
              </div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-green-100">
                <TrendingUp className="h-6 w-6 text-green-600" />
              </div>
              <div className="min-w-0">
                <p className="text-sm text-gray-500">Total Earnings</p>
                <p className="text-2xl font-bold text-gray-900">
                  R {wallet.totalEarnings.toLocaleString()}
                </p>
              </div>
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center gap-4">
              <div className="flex h-12 w-12 shrink-0 items-center justify-center rounded-lg bg-purple-100">
                <ArrowUpRight className="h-6 w-6 text-purple-600" />
              </div>
              <div className="min-w-0">
                <p className="text-sm text-gray-500">Total Withdrawn</p>
                <p className="text-2xl font-bold text-gray-900">
                  R {wallet.totalWithdrawals.toLocaleString()}
                </p>
              </div>
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Tabs */}
      <Tabs defaultValue="transactions">
        <TabsList>
          <TabsTrigger value="transactions">Transactions</TabsTrigger>
          <TabsTrigger value="withdrawals">Withdrawals</TabsTrigger>
        </TabsList>

        {/* Transactions Tab */}
        <TabsContent value="transactions" className="mt-6">
          <Card>
            <CardHeader>
              <CardTitle>Transaction History</CardTitle>
              <CardDescription>All your wallet transactions</CardDescription>
            </CardHeader>
            <CardContent>
              {transactions.length === 0 ? (
                <div className="flex flex-col items-center py-8 text-center">
                  <WalletIcon className="h-12 w-12 text-gray-300" />
                  <p className="mt-2 text-gray-500">No transactions yet</p>
                </div>
              ) : (
                <div className="space-y-4">
                  {transactions.map((transaction) => {
                    const Icon = transactionIcons[transaction.type] || ArrowDownLeft;
                    const isCredit =
                      transaction.type === TransactionType.WalletCredit ||
                      transaction.type === TransactionType.EscrowRelease;

                    return (
                      <div
                        key={transaction.id}
                        className="flex items-center justify-between border-b pb-4 last:border-0 last:pb-0"
                      >
                        <div className="flex items-center gap-4">
                          <div
                            className={`flex h-10 w-10 shrink-0 items-center justify-center rounded-full ${
                              isCredit ? 'bg-green-100' : 'bg-red-100'
                            }`}
                          >
                            <Icon
                              className={`h-5 w-5 ${isCredit ? 'text-green-600' : 'text-red-600'}`}
                            />
                          </div>
                          <div className="min-w-0">
                            <p className="font-medium text-gray-900">{transaction.description}</p>
                            <p className="text-sm text-gray-500">
                              {formatDate(transaction.createdAt)}
                            </p>
                          </div>
                        </div>
                        <div className="text-right">
                          <p
                            className={`font-semibold ${
                              isCredit ? 'text-green-600' : 'text-red-600'
                            }`}
                          >
                            {isCredit ? '+' : '-'}
                            {formatCurrency(Math.abs(transaction.amount))}
                          </p>
                          {transaction.balanceAfter != null && (
                            <p className="text-sm text-gray-500">
                              Balance: {formatCurrency(transaction.balanceAfter)}
                            </p>
                          )}
                        </div>
                      </div>
                    );
                  })}
                </div>
              )}
            </CardContent>
          </Card>
        </TabsContent>

        {/* Withdrawals Tab */}
        <TabsContent value="withdrawals" className="mt-6">
          <Card>
            <CardHeader>
              <CardTitle>Withdrawal History</CardTitle>
              <CardDescription>Track your withdrawal requests</CardDescription>
            </CardHeader>
            <CardContent>
              {withdrawals.length === 0 ? (
                <div className="flex flex-col items-center py-8 text-center">
                  <Banknote className="h-12 w-12 text-gray-300" />
                  <p className="mt-2 text-gray-500">No withdrawals yet</p>
                </div>
              ) : (
                <div className="space-y-4">
                  {withdrawals.map((withdrawal) => {
                    const methodLabels: Record<string, string> = {
                      [WithdrawalMethod.BankEFT]: 'Bank EFT',
                      [WithdrawalMethod.InstantEFT]: 'Instant EFT',
                      [WithdrawalMethod.EWallet]: 'eWallet',
                    };

                    return (
                      <div
                        key={withdrawal.id}
                        className="flex items-center justify-between border-b pb-4 last:border-0 last:pb-0"
                      >
                        <div className="flex items-center gap-4">
                          <div className="flex h-10 w-10 shrink-0 items-center justify-center rounded-full bg-blue-100">
                            {withdrawal.status === WithdrawalStatus.Completed ? (
                              <CheckCircle className="h-5 w-5 text-green-600" />
                            ) : withdrawal.status === WithdrawalStatus.Failed ? (
                              <XCircle className="h-5 w-5 text-red-600" />
                            ) : (
                              <Clock className="h-5 w-5 text-blue-600" />
                            )}
                          </div>
                          <div className="min-w-0">
                            <div className="flex flex-wrap items-center gap-2">
                              <p className="font-medium text-gray-900">
                                {methodLabels[withdrawal.method] || withdrawal.method}
                              </p>
                              <Badge className={withdrawalStatusColors[withdrawal.status] || ''}>
                                {withdrawal.status}
                              </Badge>
                            </div>
                            <p className="text-sm text-gray-500">
                              {formatDate(withdrawal.createdAt)}
                            </p>
                          </div>
                        </div>
                        <div className="flex items-center gap-3">
                          <div className="text-right">
                            <p className="font-semibold text-gray-900">
                              {formatCurrency(withdrawal.netAmount)}
                            </p>
                            {withdrawal.amount !== withdrawal.netAmount && (
                              <p className="text-sm text-gray-500">
                                Gross: {formatCurrency(withdrawal.amount)}
                              </p>
                            )}
                          </div>
                          {withdrawal.status === WithdrawalStatus.Pending && (
                            <Button
                              variant="ghost"
                              size="sm"
                              className="text-red-600"
                              onClick={() => handleCancelWithdrawal(withdrawal.id)}
                            >
                              Cancel
                            </Button>
                          )}
                        </div>
                      </div>
                    );
                  })}
                </div>
              )}
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  );
}
