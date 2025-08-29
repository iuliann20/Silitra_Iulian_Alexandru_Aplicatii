import { useEffect, useState } from "react";
import { Box, Paper, Typography, Stack, TextField, Button, Table, TableHead, TableRow, TableCell, TableBody, TableContainer, Pagination } from "@mui/material";
import { adminSearchOrders } from "../../../api/services/orderAdminService";
import { SearchOrdersRequest } from "../../../api/types/requests/SearchOrdersRequest";
import { OrderDto } from "../../../api/types/response/OrderDto";

const PAGE_SIZE = 20;

export default function AdminOrdersPage() {
  const [filters, setFilters] = useState<SearchOrdersRequest>({
    userId: "",
    status: undefined,
    fromUtc: "",
    toUtc: "",
    pageNumber: 1,
    pageSize: PAGE_SIZE,
  });
  const [items, setItems] = useState<OrderDto[]>([]);
  const [totalPages, setTotalPages] = useState(1);
  const [loading, setLoading] = useState(false);

  const load = async () => {
    setLoading(true);
    try {
      const payload: SearchOrdersRequest = {
        ...filters,
        userId: filters.userId ? filters.userId : undefined,
        fromUtc: filters.fromUtc || undefined,
        toUtc: filters.toUtc || undefined,
      };
      const res = await adminSearchOrders(payload);
      setItems(res.items);
      setTotalPages(res.totalPages || 1);
    } finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [filters.pageNumber]);

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFilters(prev => ({ ...prev, pageNumber: 1 }));
    await load();
  };

  return (
    <Box p={2} display="flex" flexDirection="column" gap={2}>
      <Typography variant="h5" fontWeight={700}>Administration • Orders</Typography>

      <Paper sx={{ p: 2 }}>
        <form onSubmit={onSubmit}>
          <Stack direction="row" spacing={2} alignItems="center" flexWrap="wrap">
            <TextField size="small" label="UserId (optional)" value={filters.userId || ""} onChange={e => setFilters(f => ({ ...f, userId: e.target.value }))} />
            <TextField size="small" label="Status (int enum)" type="number" value={filters.status ?? ""} onChange={e => setFilters(f => ({ ...f, status: e.target.value === "" ? undefined : Number(e.target.value) }))} />
            <TextField size="small" label="From UTC" type="datetime-local" value={filters.fromUtc || ""} onChange={e => setFilters(f => ({ ...f, fromUtc: e.target.value }))} />
            <TextField size="small" label="To UTC" type="datetime-local" value={filters.toUtc || ""} onChange={e => setFilters(f => ({ ...f, toUtc: e.target.value }))} />
            <Button type="submit" variant="contained">Search</Button>
            <Button color="inherit" onClick={() => setFilters({ userId: "", status: undefined, fromUtc: "", toUtc: "", pageNumber: 1, pageSize: PAGE_SIZE })}>Reset</Button>
          </Stack>
        </form>
      </Paper>

      <Paper sx={{ p: 2 }}>
        {loading ? (
          <Typography variant="body2" color="text.secondary">Loading…</Typography>
        ) : (
          <>
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>Order #</TableCell>
                    <TableCell>Status</TableCell>
                    <TableCell>Created</TableCell>
                    <TableCell>Total</TableCell>
                    <TableCell>Items</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {items.map(o => (
                    <TableRow key={o.id} hover>
                      <TableCell>{o.orderNumber}</TableCell>
                      <TableCell>{o.status as any}</TableCell>
                      <TableCell>{new Date(o.createdAtUtc).toLocaleString()}</TableCell>
                      <TableCell>€ {o.total.toFixed(2)}</TableCell>
                      <TableCell>{o.items.length}</TableCell>
                    </TableRow>
                  ))}
                  {items.length === 0 && (
                    <TableRow><TableCell colSpan={5}>No orders.</TableCell></TableRow>
                  )}
                </TableBody>
              </Table>
            </TableContainer>
            <Stack direction="row" justifyContent="center" py={2}>
              <Pagination page={filters.pageNumber} count={totalPages} onChange={(_, p) => setFilters(f => ({ ...f, pageNumber: p }))} />
            </Stack>
          </>
        )}
      </Paper>
    </Box>
  );
}
