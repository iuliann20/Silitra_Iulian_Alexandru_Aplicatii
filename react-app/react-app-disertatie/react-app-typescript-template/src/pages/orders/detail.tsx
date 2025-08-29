import { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { Box, Paper, Typography, Stack, Divider, Button, TextField } from "@mui/material";
import { getOrderById, cancelOrder } from "../../api/services/orderService";
import { OrderDto } from "../../api/types/response/OrderDto";
import { handleMessage } from "../../utils/functions";
import { Routes } from "../../constants/routes";

export default function OrderDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [order, setOrder] = useState<OrderDto | null>(null);
  const [loading, setLoading] = useState(false);
  const [reason, setReason] = useState("user cancelled");

  const load = async () => {
    if (!id) return;
    setLoading(true);
    try {
      const o = await getOrderById(id);
      setOrder(o);
    } finally { setLoading(false); }
  };

  useEffect(() => { load(); }, [id]);

  const onCancel = async () => {
    if (!id) return;
    if (!window.confirm("Cancel this order?")) return;
    await cancelOrder(id, reason);
    handleMessage("Order canceled.");
    navigate(Routes.orders);
  };

  if (loading || !order) return <Box p={2}><Typography>Loading…</Typography></Box>;

  return (
    <Box p={2} display="flex" flexDirection="column" gap={2}>
      <Stack direction="row" justifyContent="space-between" alignItems="center">
        <Typography variant="h5" fontWeight={700}>Order {order.orderNumber}</Typography>
        <Stack direction="row" spacing={1}>
          {(order.status === 0 || order.status === "Pending") && (
            <>
              <TextField size="small" value={reason} onChange={e => setReason(e.target.value)} />
              <Button color="error" onClick={onCancel}>Cancel order</Button>
            </>
          )}
          <Button onClick={() => navigate(Routes.orders)}>Back</Button>
        </Stack>
      </Stack>

      <Paper sx={{ p: 2 }}>
        <Stack spacing={1}>
          <Typography>Status: {order.status as any}</Typography>
          <Typography>Created: {new Date(order.createdAtUtc).toLocaleString()}</Typography>
          <Typography>Total: € {order.total.toFixed(2)}</Typography>
        </Stack>
        <Divider sx={{ my: 2 }} />
        <Stack spacing={1}>
          <Typography variant="h6">Items</Typography>
          {order.items.map(it => (
            <Stack key={it.productId} direction="row" justifyContent="space-between">
              <Typography>{it.productName} × {it.quantity}</Typography>
              <Typography>€ {it.lineTotal.toFixed(2)}</Typography>
            </Stack>
          ))}
        </Stack>

        <Divider sx={{ my: 2 }} />
        <Typography variant="h6">Shipping address</Typography>
        <Typography>{order.shippingAddress.fullName}</Typography>
        <Typography>{order.shippingAddress.line1}{order.shippingAddress.line2 ? `, ${order.shippingAddress.line2}` : ""}</Typography>
        <Typography>{order.shippingAddress.city}{order.shippingAddress.region ? `, ${order.shippingAddress.region}` : ""} {order.shippingAddress.postalCode}</Typography>
        <Typography>{order.shippingAddress.country}</Typography>
      </Paper>
    </Box>
  );
}
