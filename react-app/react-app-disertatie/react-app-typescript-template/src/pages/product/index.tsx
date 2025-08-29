import { useEffect, useMemo, useState } from "react";
import { useParams } from "react-router-dom";
import {
  Box, Paper, Typography, Grid, Stack, Divider, TextField, Rating, Button
} from "@mui/material";
import { ProductDetailDto } from "../../api/types/response/ProductDetailDto";
import { ProductReviewDto } from "../../api/types/response/ProductReviewDto";
import { createReview, getProductById, getReviewsForProduct } from "../../api/services/productService";
import { useAppSelector } from "../../hooks/useAppSelector";
import ShoppingCartIcon from "@mui/icons-material/ShoppingCart";
import { addItem as addUserItem, guestAddItem } from "../../api/services/cartService";
import { getOrCreateGuestKey } from "../../utils/guestKey";
import { handleMessage } from "../../utils/functions";

export default function ProductDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [product, setProduct] = useState<ProductDetailDto | null>(null);
  const [reviews, setReviews] = useState<ProductReviewDto[]>([]);
  const [loading, setLoading] = useState(true);

  const [rating, setRating] = useState<number | null>(null);
  const [comment, setComment] = useState("");
  const guestKey = useMemo(() => getOrCreateGuestKey(), []);
  const isAuthenticated = useAppSelector(s => s.app.isAuthenticated);

  const load = async (productId: string) => {
    const p = await getProductById(productId);
    const r = await getReviewsForProduct(productId);
    setProduct(p); setReviews(r);
    setLoading(false);
  };

  useEffect(() => {
    if (id) { load(id); }
  }, [id]);

  const onAddToCart = async () => {
    if (!id || !product) return;
    if (isAuthenticated) {
      await addUserItem({ productId: id, quantity: 1 });
    } else {
      await guestAddItem({ guestKey, productId: id, quantity: 1 });
    }
    handleMessage("Added to cart.");
  };

  const onSubmitReview = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!id || !rating) return;
    await createReview({ productId: id, rating, comment });
    setRating(null); setComment("");
    await load(id);
  };

  if (loading || !product) {
    return <Box p={2}><Typography>Loading...</Typography></Box>;
  }

  return (
    <Box padding={2} display="flex" flexDirection="column" gap={2}>
      <Paper sx={{ p: 3 }}>
        <Grid container spacing={3}>
          <Grid item xs={12} md={6}>
            {product.images?.length ? (
              <Box component="img" src={product.images[0]} alt={product.name} sx={{ width: "100%", maxHeight: 420, objectFit: "contain", borderRadius: 1, background: "#fafafa" }} />
            ) : (
              <Box height={420} display="flex" alignItems="center" justifyContent="center" bgcolor="#f5f5f5" borderRadius={1}>
                <Typography variant="body2" color="text.secondary">No image</Typography>
              </Box>
            )}
          </Grid>
          <Grid item xs={12} md={6}>
            <Typography variant="h5" fontWeight={700} gutterBottom>{product.name}</Typography>
            <Typography variant="h6" color="primary" gutterBottom>€ {product.price.toFixed(2)}</Typography>
            <Button startIcon={<ShoppingCartIcon />} variant="contained" sx={{ mt: 2 }} onClick={onAddToCart}>
              Add to cart
            </Button>
            <Typography variant="body1" sx={{ whiteSpace: "pre-wrap" }}>{product.description || "No description."}</Typography>
            <Divider sx={{ my: 2 }} />
            <Typography variant="body2" color="text.secondary">In stock: {product.stockQuantity}</Typography>
          </Grid>
        </Grid>
      </Paper>

      <Grid container spacing={2}>
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 2 }}>
            <Typography variant="h6" gutterBottom>Reviews</Typography>
            <Stack spacing={2}>
              {reviews.length === 0 && (
                <Typography variant="body2" color="text.secondary">No reviews yet.</Typography>
              )}
              {reviews.map((r) => (
                <Box key={r.id} border="1px solid #eee" borderRadius={1} p={2}>
                  <Rating value={r.rating} readOnly />
                  {r.comment && <Typography mt={1}>{r.comment}</Typography>}
                  <Typography variant="caption" color="text.secondary">
                    {new Date(r.createdAtUtc).toLocaleString()}
                  </Typography>
                </Box>
              ))}
            </Stack>
          </Paper>
        </Grid>

        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 2 }}>
            <Typography variant="h6" gutterBottom>Write a review</Typography>
            {!isAuthenticated ? (
              <Typography variant="body2" color="text.secondary">
                You need to be logged in to post a review.
              </Typography>
            ) : (
              <Box component="form" onSubmit={onSubmitReview} display="flex" flexDirection="column" gap={2}>
                <Rating
                  value={rating}
                  onChange={(_, v) => setRating(v)}
                />
                <TextField
                  multiline minRows={3}
                  label="Comment (optional)"
                  value={comment}
                  onChange={e => setComment(e.target.value)}
                />
                <Button type="submit" variant="contained" disabled={!rating}>
                  Submit review
                </Button>
              </Box>
            )}
          </Paper>
        </Grid>
      </Grid>
    </Box>
  );
}
