import { useEffect, useState } from "react";
import {
  Box, Paper, Typography, Stack, Button, Table, TableBody, TableCell, TableContainer,
  TableHead, TableRow, IconButton, Dialog, DialogTitle, DialogContent, DialogActions,
  TextField
} from "@mui/material";
import EditIcon from "@mui/icons-material/Edit";
import DeleteIcon from "@mui/icons-material/Delete";

import { CategoryDto } from "../../../api/types/response/CategoryDto";
import { getCategories } from "../../../api/services/productService";
import { createCategory, deleteCategory, updateCategory } from "../../../api/services/categoryAdminService";
import { UpsertCategoryRequest } from "../../../api/types/requests/UpsertCategoryRequest";
import { handleMessage } from "../../../utils/functions";

type Draft = UpsertCategoryRequest & { id?: string };

export default function AdminCategoriesPage() {
  const [items, setItems] = useState<CategoryDto[]>([]);
  const [open, setOpen] = useState(false);
  const [draft, setDraft] = useState<Draft>({ name: "", description: "" });

  const load = async () => {
    const data = await getCategories();
    setItems(data);
  };

  useEffect(() => { load(); }, []);

  const openCreate = () => { setDraft({ name: "", description: "" }); setOpen(true); };
  const openEdit = (cat: CategoryDto) => {
    setDraft({ id: cat.id, name: cat.name, description: cat.description || "" });
    setOpen(true);
  };

  const save = async () => {
    const payload: UpsertCategoryRequest = { name: draft.name.trim(), description: draft.description || "" };
    if (!payload.name) return;
    if (draft.id) {
      await updateCategory(draft.id, payload);
      handleMessage("Category updated.");
    } else {
      await createCategory(payload);
      handleMessage("Category created.");
    }
    setOpen(false);
    await load();
  };

  const remove = async (id: string) => {
    if (!window.confirm("Delete this category?")) return;
    await deleteCategory(id);
    handleMessage("Category deleted.");
    await load();
  };

  return (
    <Box p={2} display="flex" flexDirection="column" gap={2}>
      <Stack direction="row" justifyContent="space-between" alignItems="center">
        <Typography variant="h5" fontWeight={700}>Administration • Categories</Typography>
        <Button variant="contained" onClick={openCreate}>New category</Button>
      </Stack>

      <Paper sx={{ p: 2 }}>
        <TableContainer>
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Name</TableCell>
                <TableCell>Description</TableCell>
                <TableCell align="right">Actions</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {items.map(c => (
                <TableRow key={c.id} hover>
                  <TableCell>{c.name}</TableCell>
                  <TableCell>{c.description || "-"}</TableCell>
                  <TableCell align="right">
                    <IconButton onClick={() => openEdit(c)}><EditIcon /></IconButton>
                    <IconButton onClick={() => remove(c.id)}><DeleteIcon /></IconButton>
                  </TableCell>
                </TableRow>
              ))}
              {items.length === 0 && (
                <TableRow><TableCell colSpan={3}>No categories.</TableCell></TableRow>
              )}
            </TableBody>
          </Table>
        </TableContainer>
      </Paper>

      <Dialog open={open} onClose={() => setOpen(false)} fullWidth maxWidth="sm">
        <DialogTitle>{draft.id ? "Edit category" : "New category"}</DialogTitle>
        <DialogContent dividers>
          <Stack spacing={2} mt={1}>
            <TextField label="Name" value={draft.name} onChange={e => setDraft({ ...draft, name: e.target.value })} />
            <TextField label="Description" multiline minRows={3} value={draft.description || ""} onChange={e => setDraft({ ...draft, description: e.target.value })} />
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button color="inherit" onClick={() => setOpen(false)}>Cancel</Button>
          <Button variant="contained" onClick={save}>{draft.id ? "Save" : "Create"}</Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}
