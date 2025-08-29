import { useState } from "react";
import { Box, Button, Paper, TextField, Typography } from "@mui/material";
import { changePassword } from "../../../api/services/userService";

export default function PasswordPage() {
  const [currentPassword, setCurrentPassword] = useState("");
  const [newPassword, setNewPassword] = useState("");
  const [confirmNewPassword, setConfirmNewPassword] = useState("");
  const [submitting, setSubmitting] = useState(false);

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (newPassword !== confirmNewPassword) return;
    setSubmitting(true);
    try {
      await changePassword({ currentPassword, newPassword });
      setCurrentPassword(""); setNewPassword(""); setConfirmNewPassword("");
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <Box display="flex" width="100%" height="100%" justifyContent="center" alignItems="flex-start" padding={2}>
      <Paper elevation={1} sx={{ padding: 3, width: 480 }}>
        <Typography variant="h6" gutterBottom>Change password</Typography>
        <Box component="form" onSubmit={onSubmit} display="flex" flexDirection="column" gap={2}>
          <TextField type="password" label="Current password" value={currentPassword} onChange={(e) => setCurrentPassword(e.target.value)} required />
          <TextField type="password" label="New password" value={newPassword} onChange={(e) => setNewPassword(e.target.value)} required />
          <TextField type="password" label="Confirm new password" value={confirmNewPassword} onChange={(e) => setConfirmNewPassword(e.target.value)} required />
          <Button variant="contained" type="submit" disabled={submitting}>{submitting ? "Saving..." : "Save"}</Button>
        </Box>
      </Paper>
    </Box>
  );
}
