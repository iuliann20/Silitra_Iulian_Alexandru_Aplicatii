import { useEffect, useState } from "react";
import { Box, Paper, Typography, Stack, TextField, Button, Divider } from "@mui/material";
import { useNavigate } from "react-router-dom";
import { getCart } from "../../api/services/cartService";
import { CartDto } from "../../api/types/response/CartDto";
import { placeOrder } from "../../api/services/orderService";
import { handleMessage } from "../../utils/functions";
import { Routes } from "../../constants/routes";
import { useAppSelector } from "../../hooks/useAppSelector";

export default function CheckoutPage() {
  const navigate = useNavigate();
  const isAuthenticated = useAppSelector(s => s.app.isAuthenticated);

  const [cart, setCart] = useState<CartDto | null>(null);
  const [loading, setLoading] = useState(false);

  const [fullName, setFullName] = useState("");
  const [phone, setPhone] = useState("");
  const [line1, setLine1] = useState("");
  const [line2, setLine2] = useState("");
  const [city, setCity] = useState("");
  const [region, setRegion] = useState("");
  const [postalCode, setPostalCode] = useState("");
  const [country, setCountry] = useState("");

  useEffect(() => {
    (async () => {
      if (!isAuthenticated) {
        handleMessage("You must be logged in to checkout.");
        navigate(Routes.authLogin);
        return;
      }
      setLoading(true);
      try {
        const c = await getCart();
        setCart(c);
      } finally { setLoading(false); }
    })();
  }, [isAuthenticated, navigate]);

  const total = cart?.total ?? 0;

  const submit = async () => {
    if (!cart || cart.items.length === 0) return;
    const items = cart.items.map(i => ({ productId: i.productId, quantity: i.quantity }));
    const address = { fullName, phone, line1, line2, city, region, postalCode, country };

    setLoading(true);
    try {
      const res = await placeOrder({ items, address });
      handleMessage("Order placed.");
      const id = typeof res === "string" ? res : (res && (res as any).value);
      if (id) navigate(`/orders/${id}`);
      else navigate(Routes.orders);
    } finally { setLoading(false); }
  };

  return (
    <Box p={2} display="flex" flexDirection="column" gap={2}>
      <Typography variant="h5" fontWeight={700}>Checkout</Typography>

      <Paper sx={{ p: 2 }}>
        {loading && <Typography variant="body2" color="text.secondary">Loading…</Typography>}
        {!loading && (!cart || cart.items.length === 0) && (
          <Typography>No items in cart.</Typography>
        )}

        {!loading && cart && cart.items.length > 0 && (
          <Stack spacing={2}>
            {(cart.items || []).map(i => (
              <Stack key={i.productId} direction="row" justifyContent="space-between">
                <Typography>{i.productName} × {i.quantity}</Typography>
                <Typography>€ {i.lineTotal.toFixed(2)}</Typography>
              </Stack>
            ))}
            <Divider />
            <Stack direction="row" justifyContent="space-between">
              <Typography variant="h6">Total</Typography>
              <Typography variant="h6">€ {total.toFixed(2)}</Typography>
            </Stack>

            <Stack direction="row" spacing={2}>
              <TextField label="Full name" fullWidth value={fullName} onChange={e => setFullName(e.target.value)} />
              <TextField label="Phone" fullWidth value={phone} onChange={e => setPhone(e.target.value)} />
            </Stack>
            <TextField label="Address line 1" fullWidth value={line1} onChange={e => setLine1(e.target.value)} />
            <TextField label="Address line 2" fullWidth value={line2} onChange={e => setLine2(e.target.value)} />
            <Stack direction="row" spacing={2}>
              <TextField label="City" fullWidth value={city} onChange={e => setCity(e.target.value)} />
              <TextField label="Region" fullWidth value={region} onChange={e => setRegion(e.target.value)} />
            </Stack>
            <Stack direction="row" spacing={2}>
              <TextField label="Postal code" fullWidth value={postalCode} onChange={e => setPostalCode(e.target.value)} />
              <TextField label="Country" fullWidth value={country} onChange={e => setCountry(e.target.value)} />
            </Stack>

            <Stack direction="row" justifyContent="flex-end" spacing={1}>
              <Button color="inherit" onClick={() => navigate(Routes.cart)}>Back to cart</Button>
              <Button variant="contained" onClick={submit} disabled={!fullName || !phone || !line1 || !city || !region || !postalCode || !country}>
                Place order
              </Button>
            </Stack>
          </Stack>
        )}
      </Paper>
    </Box>
  );
}
