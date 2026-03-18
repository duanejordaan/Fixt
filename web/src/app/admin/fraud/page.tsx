'use client';

import { useEffect, useState, useCallback } from 'react';
import { adminApi } from '@/lib/admin-api';
import type { FraudAlert, AdminTransaction, AdminPagedResult } from '@/types/admin';
import { AdminPageHeader } from '@/components/admin/admin-page-header';
import { StatusBadge } from '@/components/admin/status-badge';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import {
  Table, TableBody, TableCell, TableHead, TableHeader, TableRow,
} from '@/components/ui/table';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs';
import { Loader2, ChevronLeft, ChevronRight, AlertTriangle, RefreshCw } from 'lucide-react';

export default function AdminFraudPage() {
  const [alerts, setAlerts] = useState<FraudAlert[]>([]);
  const [txData, setTxData] = useState<AdminPagedResult<AdminTransaction> | null>(null);
  const [loadingAlerts, setLoadingAlerts] = useState(true);
  const [loadingTx, setLoadingTx] = useState(true);
  const [txPage, setTxPage] = useState(1);
  const [minAmount, setMinAmount] = useState('');
  const [maxAmount, setMaxAmount] = useState('');

  const loadAlerts = async () => {
    setLoadingAlerts(true);
    try {
      const data = await adminApi.getFraudAlerts();
      setAlerts(data);
    } catch (error) {
      console.error('Failed to load alerts:', error);
    } finally {
      setLoadingAlerts(false);
    }
  };

  const loadTransactions = useCallback(async () => {
    setLoadingTx(true);
    try {
      const data = await adminApi.getTransactions({
        minAmount: minAmount ? parseFloat(minAmount) : undefined,
        maxAmount: maxAmount ? parseFloat(maxAmount) : undefined,
        page: txPage,
        pageSize: 30,
      });
      setTxData(data);
    } catch (error) {
      console.error('Failed to load transactions:', error);
    } finally {
      setLoadingTx(false);
    }
  }, [txPage, minAmount, maxAmount]);

  useEffect(() => { loadAlerts(); }, []);
  useEffect(() => { loadTransactions(); }, [loadTransactions]);

  const formatCurrency = (amount: number) =>
    `R${amount.toLocaleString('en-ZA', { minimumFractionDigits: 2 })}`;

  const severityIcon = (severity: string) => {
    const colors: Record<string, string> = {
      Critical: 'text-red-600',
      High: 'text-orange-500',
      Medium: 'text-yellow-500',
      Low: 'text-blue-500',
    };
    return <AlertTriangle className={`h-4 w-4 ${colors[severity] || 'text-gray-400'}`} />;
  };

  return (
    <div>
      <AdminPageHeader
        title="Fraud Monitoring"
        description="Detect suspicious activity and explore transactions"
        actions={
          <Button variant="outline" size="sm" onClick={loadAlerts}>
            <RefreshCw className="h-4 w-4 mr-2" /> Refresh Alerts
          </Button>
        }
      />

      <Tabs defaultValue="alerts">
        <TabsList className="mb-6">
          <TabsTrigger value="alerts">
            Alerts {alerts.length > 0 && `(${alerts.length})`}
          </TabsTrigger>
          <TabsTrigger value="transactions">Transaction Explorer</TabsTrigger>
        </TabsList>

        <TabsContent value="alerts">
          {loadingAlerts ? (
            <div className="flex items-center justify-center py-20">
              <Loader2 className="h-6 w-6 animate-spin text-gray-400" />
            </div>
          ) : alerts.length === 0 ? (
            <Card>
              <CardContent className="py-20 text-center">
                <p className="text-green-600 font-medium">No fraud alerts detected</p>
                <p className="text-gray-500 text-sm mt-1">All systems appear healthy.</p>
              </CardContent>
            </Card>
          ) : (
            <div className="space-y-3">
              {alerts.map((alert, idx) => (
                <Card key={idx}>
                  <CardContent className="p-4">
                    <div className="flex items-start gap-3">
                      <div className="mt-0.5 shrink-0">{severityIcon(alert.severity)}</div>
                      <div className="flex-1 min-w-0">
                        <div className="flex items-center gap-2 flex-wrap">
                          <StatusBadge status={alert.severity} />
                          <StatusBadge status={alert.alertType} />
                          {alert.userName && (
                            <span className="text-sm text-gray-500">{alert.userName}</span>
                          )}
                        </div>
                        <p className="mt-1 text-sm text-gray-700">{alert.description}</p>
                        <div className="flex items-center gap-4 mt-2 text-xs text-gray-400">
                          {alert.amount != null && (
                            <span>Amount: {formatCurrency(alert.amount)}</span>
                          )}
                          <span>{new Date(alert.detectedAt).toLocaleString()}</span>
                        </div>
                      </div>
                    </div>
                  </CardContent>
                </Card>
              ))}
            </div>
          )}
        </TabsContent>

        <TabsContent value="transactions">
          <Card className="mb-6">
            <CardContent className="p-4">
              <div className="flex flex-col gap-4 sm:flex-row sm:items-center">
                <div className="flex gap-2 flex-1">
                  <Input
                    placeholder="Min amount..."
                    type="number"
                    value={minAmount}
                    onChange={(e) => setMinAmount(e.target.value)}
                    className="max-w-[150px]"
                  />
                  <Input
                    placeholder="Max amount..."
                    type="number"
                    value={maxAmount}
                    onChange={(e) => setMaxAmount(e.target.value)}
                    className="max-w-[150px]"
                  />
                  <Button variant="outline" onClick={() => { setTxPage(1); loadTransactions(); }}>
                    Filter
                  </Button>
                </div>
              </div>
            </CardContent>
          </Card>

          <Card>
            <CardContent className="p-0">
              {loadingTx ? (
                <div className="flex items-center justify-center py-20">
                  <Loader2 className="h-6 w-6 animate-spin text-gray-400" />
                </div>
              ) : !txData || txData.items.length === 0 ? (
                <div className="text-center py-20 text-gray-500">No transactions found.</div>
              ) : (
                <>
                  <div className="overflow-x-auto">
                    <Table>
                      <TableHeader>
                        <TableRow>
                          <TableHead>Reference</TableHead>
                          <TableHead>Type</TableHead>
                          <TableHead className="text-right">Amount</TableHead>
                          <TableHead>Description</TableHead>
                          <TableHead className="text-right">Balance After</TableHead>
                          <TableHead>Date</TableHead>
                        </TableRow>
                      </TableHeader>
                      <TableBody>
                        {txData.items.map((tx) => (
                          <TableRow key={tx.id}>
                            <TableCell className="font-mono text-sm">{tx.referenceNumber}</TableCell>
                            <TableCell><StatusBadge status={tx.type} /></TableCell>
                            <TableCell className="text-right font-medium">{formatCurrency(tx.amount)}</TableCell>
                            <TableCell className="max-w-[200px] truncate text-gray-500 text-sm">
                              {tx.description}
                            </TableCell>
                            <TableCell className="text-right text-gray-500">
                              {tx.balanceAfter != null ? formatCurrency(tx.balanceAfter) : '-'}
                            </TableCell>
                            <TableCell className="text-gray-500 text-sm">
                              {new Date(tx.createdAt).toLocaleString()}
                            </TableCell>
                          </TableRow>
                        ))}
                      </TableBody>
                    </Table>
                  </div>

                  {txData.totalPages > 1 && (
                    <div className="flex items-center justify-between border-t px-4 py-3">
                      <span className="text-sm text-gray-500">{txData.totalCount} transactions</span>
                      <div className="flex gap-2">
                        <Button variant="outline" size="sm" disabled={!txData.hasPreviousPage} onClick={() => setTxPage(p => p - 1)}>
                          <ChevronLeft className="h-4 w-4" />
                        </Button>
                        <Button variant="outline" size="sm" disabled={!txData.hasNextPage} onClick={() => setTxPage(p => p + 1)}>
                          <ChevronRight className="h-4 w-4" />
                        </Button>
                      </div>
                    </div>
                  )}
                </>
              )}
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  );
}
