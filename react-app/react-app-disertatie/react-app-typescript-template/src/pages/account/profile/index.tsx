import { useEffect, useState } from "react";
import { Box, Button, Paper, TextField, Typography } from "@mui/material";
import { getProfile, updateProfile } from "../../../api/services/userService";
import { setUserLocalStorage } from "../../../store/browser/setItem";

export default function ProfilePage() {
  const [firstName, setFirstName] = useState<string>("");
  const [lastName, setLastName] = useState<string>("");
  const [phone, setPhone] = useState<string>("");

  useEffect(() => {
    (async () => {
      const p = await getProfile();
      setFirstName(p.firstName || "");
      setLastName(p.lastName || "");
      setPhone(p.phone || "");
    })();
  }, []);

  const onSave = async (e: React.FormEvent) => {
    e.preventDefault();
    await updateProfile({ firstName, lastName, phone });
    const p = await getProfile();
    setUserLocalStorage(p);
  };

  return (
    <Box display="flex" width="100%" height="100%" justifyContent="center" alignItems="flex-start" padding={2}>
      <Paper elevation={1} sx={{ padding: 3, width: 600 }}>
        <Typography variant="h6" gutterBottom>
          My Profile
        </Typography>
        <Box component="form" onSubmit={onSave} display="flex" flexDirection="column" gap={2}>
          <TextField label="First name" value={firstName} onChange={(e) => setFirstName(e.target.value)} />
          <TextField label="Last name" value={lastName} onChange={(e) => setLastName(e.target.value)} />
          <TextField label="Phone" value={phone} onChange={(e) => setPhone(e.target.value)} />
          <Button type="submit" variant="contained">Save changes</Button>
        </Box>
      </Paper>
    </Box>
  );
}
