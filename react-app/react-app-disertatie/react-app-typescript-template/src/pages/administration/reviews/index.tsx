import { useEffect, useState } from "react";
import {
  Box, Paper, Typography, Table, TableHead, TableRow, TableCell,
  TableBody, TableContainer, IconButton, Stack
} from "@mui/material";
import DoneIcon from "@mui/icons-material/Done";
import ClearIcon from "@mui/icons-material/Clear";
import { getPendingReviews, approveReview, rejectReview } from "../../../api/services/reviewAdminService";
import { handleMessage } from "../../../utils/functions";
import { ReviewAdminDto } from "../../../api/types/response/ReviewAdminDto";

export default function AdminReviewsPage() {
  const [reviews, setReviews] = useState<ReviewAdminDto[]>([]);
  const [loading, setLoading] = useState(false);

  const load = async () => {
    setLoading(true);
    try {
      const data = await getPendingReviews();
      setReviews(Array.isArray(data) ? data : []);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => { load(); }, []);

  const onApprove = async (id: string) => {
    await approveReview(id);
    handleMessage("Review approved.");
    await load();
  };

  const onReject = async (id: string) => {
    if (!window.confirm("Reject this review?")) return;
    await rejectReview(id);
    handleMessage("Review rejected.");
    await load();
  };

  return (
    <Box p={2} display="flex" flexDirection="column" gap={2}>
      <Typography variant="h5" fontWeight={700}>Administration • Pending Reviews</Typography>

      <Paper sx={{ p: 2 }}>
        {loading ? (
          <Typography variant="body2" color="text.secondary">Loading…</Typography>
        ) : (
          <TableContainer>
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>ProductId</TableCell>
                  <TableCell>Rating</TableCell>
                  <TableCell>Comment</TableCell>
                  <TableCell>Created</TableCell>
                  <TableCell align="right">Actions</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {reviews.map((r) => (
                  <TableRow key={r.id} hover>
                    <TableCell>{r.productId}</TableCell>
                    <TableCell>{r.rating}</TableCell>
                    <TableCell>{r.comment || "-"}</TableCell>
                    <TableCell>{new Date(r.createdAtUtc).toLocaleString()}</TableCell>
                    <TableCell align="right">
                      <Stack direction="row" spacing={1}>
                        <IconButton color="success" onClick={() => onApprove(r.id)}><DoneIcon /></IconButton>
                        <IconButton color="error" onClick={() => onReject(r.id)}><ClearIcon /></IconButton>
                      </Stack>
                    </TableCell>
                  </TableRow>
                ))}
                {reviews.length === 0 && (
                  <TableRow><TableCell colSpan={5}>No pending reviews.</TableCell></TableRow>
                )}
              </TableBody>
            </Table>
          </TableContainer>
        )}
      </Paper>
    </Box>
  );
}
