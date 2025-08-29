import { useEffect, useState } from "react";
import { Box, Paper, Typography, Table, TableHead, TableRow, TableCell, TableBody, TableContainer, Pagination, Stack, Button } from "@mui/material";
import { useNavigate } from "react-router-dom";
import { getMyOrders } from "../../api/services/orderService";
import { OrderDto } from "../../api/types/response/OrderDto";

const PAGE_SIZE = 20;

export default function MyOrdersPage() {
  const navigate = useNavigate();
  const [pageNumber, setPageNumber] = useState(1);
  const [items, setItems] = useState<OrderDto[]>([]);
  const [totalPages, setTotalPages] = useState(1);
  const [loading, setLoading] = useState(false);

  const load = async () => {
    setLoading(true);
    try {
      const res = await getMyOrders(pageNumber, PAGE_SIZE);
      setItems(res.items);
      setTotalPages(res.totalPages || 1);
    } finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [pageNumber]);

  return (
    <Box p={2} display="flex" flexDirection="column" gap={2}>
      <Typography variant="h5" fontWeight={700}>My Orders</Typography>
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
                    <TableCell align="right">Actions</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {items.map(o => (
                    <TableRow key={o.id} hover>
                      <TableCell>{o.orderNumber}</TableCell>
                      <TableCell>{o.status as any}</TableCell>
                      <TableCell>{new Date(o.createdAtUtc).toLocaleString()}</TableCell>
                      <TableCell>€ {o.total.toFixed(2)}</TableCell>
                      <TableCell align="right">
                        <Button size="small" onClick={() => navigate(`/orders/${o.id}`)}>Details</Button>
                      </TableCell>
                    </TableRow>
                  ))}
                  {items.length === 0 && (
                    <TableRow><TableCell colSpan={5}>No orders.</TableCell></TableRow>
                  )}
                </TableBody>
              </Table>
            </TableContainer>
            <Stack direction="row" justifyContent="center" py={2}>
              <Pagination page={pageNumber} count={totalPages} onChange={(_, p) => setPageNumber(p)} />
            </Stack>
          </>
        )}
      </Paper>
    </Box>
  );
}
