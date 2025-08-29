import { useEffect, useState } from "react";
import { Box, Button, IconButton, Paper, Stack, TextField, Typography } from "@mui/material";
import { AddressResponse } from "../../../api/types/response/AddressResponse";
import { createAddress, deleteAddress, getAddresses, setDefaultAddress, updateAddress } from "../../../api/services/userService";
import DeleteIcon from "@mui/icons-material/Delete";
import StarIcon from "@mui/icons-material/Star";

type Draft = {
  id?: string;
  street: string;
  city: string;
  zipCode: string;
  country: string;
  isDefault?: boolean;
};

export default function AddressesPage() {
  const [addresses, setAddresses] = useState<AddressResponse[]>([]);
  const [draft, setDraft] = useState<Draft>({ street: "", city: "", zipCode: "", country: "" });

  const load = async () => {
    const list = await getAddresses();
    setAddresses(list);
  };

  useEffect(() => { load(); }, []);

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (draft.id) {
      await updateAddress(draft.id, { street: draft.street, city: draft.city, zipCode: draft.zipCode, country: draft.country });
    } else {
      await createAddress({ ...draft, isDefault: false });
    }
    setDraft({ street: "", city: "", zipCode: "", country: "" });
    await load();
  };

  return (
    <Box display="flex" gap={2} padding={2}>
      <Paper elevation={1} sx={{ padding: 3, width: 480 }}>
        <Typography variant="h6" gutterBottom>
          {draft.id ? "Edit address" : "Add address"}
        </Typography>
        <Box component="form" onSubmit={onSubmit} display="flex" flexDirection="column" gap={2}>
          <TextField label="Street" value={draft.street} onChange={(e) => setDraft({ ...draft, street: e.target.value })} required />
          <TextField label="City" value={draft.city} onChange={(e) => setDraft({ ...draft, city: e.target.value })} required />
          <TextField label="Zip code" value={draft.zipCode} onChange={(e) => setDraft({ ...draft, zipCode: e.target.value })} required />
          <TextField label="Country" value={draft.country} onChange={(e) => setDraft({ ...draft, country: e.target.value })} required />
          <Button type="submit" variant="contained">{draft.id ? "Save" : "Add"}</Button>
          {draft.id && (
            <Button color="inherit" onClick={() => setDraft({ street: "", city: "", zipCode: "", country: "" })}>Cancel</Button>
          )}
        </Box>
      </Paper>

      <Paper elevation={1} sx={{ padding: 3, flex: 1 }}>
        <Typography variant="h6" gutterBottom>My addresses</Typography>
        <Stack spacing={2}>
          {addresses.map(a => (
            <Paper key={a.id} sx={{ padding: 2, border: a.isDefault ? "2px solid #1976d2" : "1px solid #e0e0e0" }}>
              <Box display="flex" justifyContent="space-between" alignItems="center">
                <Box>
                  <Typography>{a.street}</Typography>
                  <Typography variant="body2" color="text.secondary">{a.city}, {a.zipCode}, {a.country}</Typography>
                </Box>
                <Box>
                  <IconButton onClick={() => setDraft({ id: a.id, street: a.street, city: a.city, zipCode: a.zipCode, country: a.country })}>
                    Edit
                  </IconButton>
                  <IconButton onClick={async () => { await deleteAddress(a.id); await load(); }}>
                    <DeleteIcon />
                  </IconButton>
                  <IconButton onClick={async () => { await setDefaultAddress(a.id); await load(); }} color={a.isDefault ? "primary" : "default"}>
                    <StarIcon />
                  </IconButton>
                </Box>
              </Box>
            </Paper>
          ))}
        </Stack>
      </Paper>
    </Box>
  );
}
