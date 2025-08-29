import { useEffect, useMemo, useState } from "react";
import {
  Box, Paper, Typography, IconButton, Stack, Button, TextField, Divider
} from "@mui/material";
import DeleteIcon from "@mui/icons-material/Delete";
import AddIcon from "@mui/icons-material/Add";
import RemoveIcon from "@mui/icons-material/Remove";

import { CartDto, } from "../../api/types/response/CartDto";
import { getCart, addItem, setQuantity, removeItem, clearCart,
         getGuestCart, guestAddItem, guestSetQuantity, guestRemoveItem, mergeGuestCart } from "../../api/services/cartService";
import { useAppSelector } from "../../hooks/useAppSelector";
import { getOrCreateGuestKey, getGuestKey } from "../../utils/guestKey";
import { handleMessage } from "../../utils/functions";
import { useNavigate } from "react-router-dom";
import { Routes } from "../../constants/routes";

export default function CartPage() {
  const isAuthenticated = useAppSelector(s => s.app.isAuthenticated);
  const [cart, setCart] = useState<CartDto | null>(null);
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();
  const guestKey = useMemo(() => getOrCreateGuestKey(), []);

  const load = async () => {
    setLoading(true);
    try {
      if (isAuthenticated) {
        // dacă tocmai am intrat logat și aveam guest cart, îl unim
        const gk = getGuestKey();
        if (gk) {
          try { await mergeGuestCart(gk); } catch {}
        }
        const c = await getCart();
        setCart(c);
      } else {
        const c = await getGuestCart(guestKey);
        setCart(c);
      }
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, [isAuthenticated]);

  const changeQty = async (productId: string, quantity: number) => {
    if (quantity < 1) return;
    if (isAuthenticated) await setQuantity(productId, quantity);
    else await guestSetQuantity(guestKey, productId, quantity);
    await load();
  };

  const removeLine = async (productId: string) => {
    if (isAuthenticated) await removeItem(productId);
    else await guestRemoveItem(guestKey, productId);
    await load();
  };

  const clearAll = async () => {
    if (isAuthenticated) await clearCart();
    else {
      // la guest nu avem endpoint de clear; ștergem linie cu linie
      const ids = (cart?.items || []).map(i => i.productId);
      for (const id of ids) { await guestRemoveItem(guestKey, id); }
    }
    await load();
  };

  const total = cart?.total ?? 0;

  return (
    <Box p={2} display="flex" flexDirection="column" gap={2}>
      <Typography variant="h5" fontWeight={700}>Your Cart</Typography>

      <Paper sx={{ p: 2 }}>
        {loading && <Typography variant="body2" color="text.secondary">Loading…</Typography>}
        {!loading && (cart?.items?.length ?? 0) === 0 && (
          <Typography>No items in cart.</Typography>
        )}

        {!loading && (cart?.items?.length ?? 0) > 0 && (
          <Stack spacing={2}>
            {(cart?.items || []).map((it) => (
              <Stack key={it.productId} direction="row" alignItems="center" spacing={2} border="1px solid #eee" p={1} borderRadius={1}>
                <Box flex={1}>
                  <Typography fontWeight={600}>{it.productName}</Typography>
                  <Typography variant="body2" color="text.secondary">€ {it.unitPrice.toFixed(2)} / unit</Typography>
                </Box>

                <Stack direction="row" alignItems="center" spacing={1}>
                  <IconButton onClick={() => changeQty(it.productId, it.quantity - 1)}><RemoveIcon /></IconButton>
                  <TextField size="small" value={it.quantity} sx={{ width: 70 }} inputProps={{ readOnly: true, style: { textAlign: "center" } }} />
                  <IconButton onClick={() => changeQty(it.productId, it.quantity + 1)}><AddIcon /></IconButton>
                </Stack>

                <Typography width={120} textAlign="right">€ {it.lineTotal.toFixed(2)}</Typography>

                <IconButton color="error" onClick={() => removeLine(it.productId)}><DeleteIcon /></IconButton>
              </Stack>
            ))}

            <Divider />
            <Stack direction="row" justifyContent="space-between" alignItems="center">
              <Typography variant="h6">Total: € {total.toFixed(2)}</Typography>
              <Stack direction="row" spacing={1}>
                <Button color="inherit" onClick={clearAll}>Clear</Button>
                <Button variant="contained" onClick={() => navigate(Routes.checkout)}>Checkout</Button>
              </Stack>
            </Stack>
          </Stack>
        )}
      </Paper>
    </Box>
  );
}
