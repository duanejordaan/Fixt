'use client';

import { useEffect, useState } from 'react';
import { useParams, useRouter } from 'next/navigation';
import { adminApi } from '@/lib/admin-api';
import type { AdminEscrowDetail } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import {
  Table, TableBody, TableCell, TableHead, TableHeader, TableRow,
} from '@/components/ui/table';
import { Loader2, ArrowLeft } from 'lucide-react';
import { toast } from 'sonner';

export default function AdminEscrowDetailPage() {
  const { id } = useParams<{ id: string }>();
  const router = useRouter();
  const [escrow, setEscrow] = useState<AdminEscrowDetail | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function load() {
      try {
        const data = await adminApi.getEscrowDetail(id);
        setEscrow(data);
      } catch {
        toast.error('Failed to load escrow details');
      } finally {
        setLoading(false);
      }
    }
    load();
  }, [id]);

  if (loading) {
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <Loader2 className="h-8 w-8 animate-spin text-gray-400" />
      </div>
    );
  }

  if (!escrow) {
    return <div className="text-center text-gray-500 py-10">Escrow account not found.</div>;
  }

  const formatCurrency = (amount: number) =>
    `R${amount.toLocaleString('en-ZA', { minimumFractionDigits: 2 })}`;

  return (
    <div>
      <AdminPageHeader
        title={`Escrow: ${escrow.jobTitle}`}
        description={`Account ${escrow.id.slice(0, 8)}...`}
        actions={
          <Button variant="outline" size="sm" onClick={() => router.back()}>
            <ArrowLeft className="h-4 w-4 mr-2" /> Back
          </Button>
        }
      />

      <div className="grid gap-6 lg:grid-cols-3 mb-6">
        <Card>
          <CardContent className="p-6">
            <dt className="text-sm text-gray-500">Total Amount</dt>
            <dd className="text-2xl font-bold">{formatCurrency(escrow.totalAmount)}</dd>
          </CardContent>
        </Card>
        <Card>
          <CardContent className="p-6">
            <dt className="text-sm text-gray-500">Currently Held</dt>
            <dd className="text-2xl font-bold text-blue-600">{formatCurrency(escrow.heldAmount)}</dd>
          </CardContent>
        </Card>
        <Card>
          <CardContent className="p-6">
            <dt className="text-sm text-gray-500">Status</dt>
            <dd className="mt-1">
              <StatusBadge status={escrow.isClosed ? 'Closed' : escrow.isFullyFunded ? 'Funded' : 'Pending'} />
            </dd>
          </CardContent>
        </Card>
      </div>

      <Card className="mb-6">
        <CardHeader>
          <CardTitle>Breakdown</CardTitle>
        </CardHeader>
        <CardContent>
          <dl className="grid grid-cols-2 gap-4 sm:grid-cols-4">
            <div>
              <dt className="text-sm text-gray-500">Funded</dt>
              <dd className="font-medium">{formatCurrency(escrow.fundedAmount)}</dd>
            </div>
            <div>
              <dt className="text-sm text-gray-500">Released</dt>
              <dd className="font-medium text-green-600">{formatCurrency(escrow.releasedAmount)}</dd>
            </div>
            <div>
              <dt className="text-sm text-gray-500">Refunded</dt>
              <dd className="font-medium text-orange-600">{formatCurrency(escrow.refundedAmount)}</dd>
            </div>
            <div>
              <dt className="text-sm text-gray-500">Held</dt>
              <dd className="font-medium text-blue-600">{formatCurrency(escrow.heldAmount)}</dd>
            </div>
          </dl>
        </CardContent>
      </Card>

      <Card>
        <CardHeader>
          <CardTitle>Transaction Ledger</CardTitle>
        </CardHeader>
        <CardContent className="p-0">
          {escrow.transactions.length === 0 ? (
            <div className="text-center py-10 text-gray-500">No transactions yet.</div>
          ) : (
            <div className="overflow-x-auto">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Reference</TableHead>
                    <TableHead>Type</TableHead>
                    <TableHead className="text-right">Amount</TableHead>
                    <TableHead>Description</TableHead>
                    <TableHead>Date</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {escrow.transactions.map((tx) => (
                    <TableRow key={tx.id}>
                      <TableCell className="font-mono text-sm">{tx.referenceNumber}</TableCell>
                      <TableCell><StatusBadge status={tx.type} /></TableCell>
                      <TableCell className="text-right font-medium">{formatCurrency(tx.amount)}</TableCell>
                      <TableCell className="text-gray-500 max-w-[200px] truncate">{tx.description}</TableCell>
                      <TableCell className="text-gray-500 text-sm">
                        {new Date(tx.createdAt).toLocaleString()}
                      </TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
