import { useEffect, useMemo, useState } from "react";
import {
  Box, Paper, Typography, Grid, TextField, Button, MenuItem, Select, InputLabel, FormControl,
  TableContainer, Table, TableHead, TableRow, TableCell, TableBody, IconButton, Dialog, DialogTitle,
  DialogContent, DialogActions, Checkbox, Stack, Pagination
} from "@mui/material";
import EditIcon from "@mui/icons-material/Edit";
import DeleteIcon from "@mui/icons-material/Delete";

import { CategoryDto } from "../../../api/types/response/CategoryDto";
import { ProductListItemDto } from "../../../api/types/response/ProductListItemDto";
import { PagedResult } from "../../../api/types/response/PagedResult";
import { SearchProductsRequest } from "../../../api/types/requests/SearchProductsRequest";
import { getCategories, searchProducts, getProductById } from "../../../api/services/productService";
import { UpsertProductRequest } from "../../../api/types/requests/UpsertProductRequest";
import { createProduct, updateProduct, deleteProductById } from "../../../api/services/productAdminService";
import { handleErrorMessage, handleMessage } from "../../../utils/functions";

const DEFAULT_PAGE_SIZE = 10;

type Draft = UpsertProductRequest & { id?: string };

export default function AdminProductsPage() {
  const [categories, setCategories] = useState<CategoryDto[]>([]);
  const [text, setText] = useState("");
  const [categoryId, setCategoryId] = useState<string>("");
  const [onlyActive, setOnlyActive] = useState<string>("all");
  const [sortBy, setSortBy] = useState<"price" | "createdAt" | "name" | "">("createdAt");
  const [sortOrder, setSortOrder] = useState<"asc" | "desc" | "">("desc");
  const [pageNumber, setPageNumber] = useState(1);

  const [result, setResult] = useState<PagedResult<ProductListItemDto> | null>(null);
  const totalPages = result?.totalPages || 1;

  const [open, setOpen] = useState(false);
  const [draft, setDraft] = useState<Draft>({
    name: "",
    description: "",
    price: 0,
    stockQuantity: 0,
    categoryId: "",
    isActive: true,
    images: [],
  });

  useEffect(() => {
    (async () => {
      const cats = await getCategories();
      setCategories(cats);
    })();
  }, []);

  const payload: SearchProductsRequest = useMemo(() => ({
    categoryId: categoryId || null,
    text: text || null,
    priceMin: null,
    priceMax: null,
    onlyActive: onlyActive === "all" ? true : (onlyActive === "active" ? true : false), 
    pageNumber,
    pageSize: DEFAULT_PAGE_SIZE,
    sortBy: (sortBy || null) as any,
    sortOrder: (sortOrder || null) as any,
  }), [categoryId, text, onlyActive, pageNumber, sortBy, sortOrder]);

  const load = async () => {
    const data = await searchProducts(payload);
    setResult(data);
  };

  useEffect(() => { load(); }, [pageNumber, sortBy, sortOrder]); 
  const onFilterSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setPageNumber(1);
    await load();
  };

  const openCreate = () => {
    setDraft({
      name: "",
      description: "",
      price: 0,
      stockQuantity: 0,
      categoryId: "",
      isActive: true,
      images: [],
    });
    setOpen(true);
  };

  const openEdit = async (id: string) => {
    const p = await getProductById(id);
    setDraft({
      id: p.id,
      name: p.name,
      description: p.description || "",
      price: p.price,
      stockQuantity: p.stockQuantity,
      categoryId: p.categoryId,
      isActive: p.isActive,
      images: p.images || [],
    });
    setOpen(true);
  };

  const saveDraft = async () => {
    try {
      const payload: UpsertProductRequest = {
        name: draft.name.trim(),
        description: draft.description || "",
        price: Number(draft.price),
        stockQuantity: Number(draft.stockQuantity),
        categoryId: draft.categoryId,
        isActive: !!draft.isActive,
        images: (draft.images || []).map(x => x.trim()).filter(Boolean),
      };

      if (!payload.name || !payload.categoryId) {
        handleErrorMessage(null, "Name și Category sunt obligatorii.");
        return;
      }

      if (draft.id) {
        await updateProduct(draft.id, payload);
        handleMessage("Product updated.");
      } else {
        await createProduct(payload);
        handleMessage("Product created.");
      }

      setOpen(false);
      await load();
    } catch (e) {
    }
  };

  const deleteRow = async (id: string) => {
    if (!window.confirm("Delete this product?")) return;
    await deleteProductById(id);
    handleMessage("Product deleted.");
    await load();
  };

  const imagesText = (draft.images || []).join("\n");

  return (
    <Box p={2} display="flex" flexDirection="column" gap={2}>
      <Typography variant="h5" fontWeight={700}>Administration • Products</Typography>

      <Paper sx={{ p: 2 }}>
        <Box component="form" onSubmit={onFilterSubmit} display="grid" gridTemplateColumns="repeat(6, 1fr)" gap={2}>
          <TextField label="Search text" size="small" value={text} onChange={e => setText(e.target.value)} />
          <FormControl size="small">
            <InputLabel id="cat">Category</InputLabel>
            <Select labelId="cat" label="Category" value={categoryId} onChange={e => setCategoryId(e.target.value)}>
              <MenuItem value="">All</MenuItem>
              {categories.map(c => <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>)}
            </Select>
          </FormControl>
          <FormControl size="small">
            <InputLabel id="only-active">Status</InputLabel>
            <Select labelId="only-active" label="Status" value={onlyActive} onChange={e => setOnlyActive(e.target.value)}>
              <MenuItem value="all">All</MenuItem>
              <MenuItem value="active">Active</MenuItem>
              <MenuItem value="inactive">Inactive</MenuItem>
            </Select>
          </FormControl>
          <FormControl size="small">
            <InputLabel id="sortby">Sort by</InputLabel>
            <Select labelId="sortby" label="Sort by" value={sortBy} onChange={e => setSortBy(e.target.value as any)}>
              <MenuItem value="createdAt">Created</MenuItem>
              <MenuItem value="price">Price</MenuItem>
              <MenuItem value="name">Name</MenuItem>
            </Select>
          </FormControl>
          <FormControl size="small">
            <InputLabel id="sortorder">Order</InputLabel>
            <Select labelId="sortorder" label="Order" value={sortOrder} onChange={e => setSortOrder(e.target.value as any)}>
              <MenuItem value="desc">Desc</MenuItem>
              <MenuItem value="asc">Asc</MenuItem>
            </Select>
          </FormControl>

          <Stack direction="row" spacing={1} alignItems="center">
            <Button type="submit" variant="contained">Apply</Button>
            <Button color="inherit" onClick={() => { setText(""); setCategoryId(""); setOnlyActive("all"); setPageNumber(1); setSortBy("createdAt"); setSortOrder("desc"); load(); }}>Reset</Button>
          </Stack>
        </Box>
      </Paper>

      <Paper sx={{ p: 2 }}>
        <Stack direction="row" justifyContent="space-between" alignItems="center" mb={1}>
          <Typography variant="h6">Products</Typography>
          <Button variant="contained" onClick={openCreate}>New product</Button>
        </Stack>

        <TableContainer>
          <Table size="small">
            <TableHead>
              <TableRow>
                <TableCell>Name</TableCell>
                <TableCell>Price</TableCell>
                <TableCell>Stock</TableCell>
                <TableCell>Active</TableCell>
                <TableCell>Category</TableCell>
                <TableCell align="right">Actions</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {(result?.items || []).map(p => (
                <TableRow key={p.id} hover>
                  <TableCell>{p.name}</TableCell>
                  <TableCell>€ {p.price.toFixed(2)}</TableCell>
                  <TableCell></TableCell>
                  <TableCell>{p.isActive ? "Yes" : "No"}</TableCell>
                  <TableCell>{categories.find(c => c.id === p.categoryId)?.name || "-"}</TableCell>
                  <TableCell align="right">
                    <IconButton onClick={() => openEdit(p.id)}><EditIcon /></IconButton>
                    <IconButton onClick={() => deleteRow(p.id)}><DeleteIcon /></IconButton>
                  </TableCell>
                </TableRow>
              ))}
              {(!result || result.items.length === 0) && (
                <TableRow><TableCell colSpan={6}>No products.</TableCell></TableRow>
              )}
            </TableBody>
          </Table>
        </TableContainer>

        <Stack direction="row" justifyContent="center" py={2}>
          <Pagination
            page={pageNumber}
            onChange={(_, p) => setPageNumber(p)}
            count={totalPages}
            color="primary"
          />
        </Stack>
      </Paper>

      <Dialog open={open} onClose={() => setOpen(false)} fullWidth maxWidth="md">
        <DialogTitle>{draft.id ? "Edit product" : "New product"}</DialogTitle>
        <DialogContent dividers>
          <Grid container spacing={2} mt={0.5}>
            <Grid item xs={12} md={6}>
              <TextField fullWidth label="Name" value={draft.name} onChange={e => setDraft({ ...draft, name: e.target.value })} />
            </Grid>
            <Grid item xs={12} md={6}>
              <FormControl fullWidth>
                <InputLabel id="cat2">Category</InputLabel>
                <Select
                  labelId="cat2"
                  label="Category"
                  value={draft.categoryId}
                  onChange={e => setDraft({ ...draft, categoryId: e.target.value })}
                >
                  {categories.map(c => <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>)}
                </Select>
              </FormControl>
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth multiline minRows={3}
                label="Description"
                value={draft.description || ""}
                onChange={e => setDraft({ ...draft, description: e.target.value })}
              />
            </Grid>
            <Grid item xs={12} md={4}>
              <TextField
                fullWidth type="number"
                label="Price (€)"
                value={draft.price}
                onChange={e => setDraft({ ...draft, price: Number(e.target.value) })}
              />
            </Grid>
            <Grid item xs={12} md={4}>
              <TextField
                fullWidth type="number"
                label="Stock quantity"
                value={draft.stockQuantity}
                onChange={e => setDraft({ ...draft, stockQuantity: Number(e.target.value) })}
              />
            </Grid>
            <Grid item xs={12} md={4} display="flex" alignItems="center">
              <Checkbox
                checked={!!draft.isActive}
                onChange={e => setDraft({ ...draft, isActive: e.target.checked })}
              />
              <Typography>Active</Typography>
            </Grid>
            <Grid item xs={12}>
              <TextField
                fullWidth multiline minRows={4}
                label={"Images (one URL per line)"}
                value={imagesText}
                onChange={e => setDraft({ ...draft, images: e.target.value.split("\n") })}
              />
            </Grid>
          </Grid>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setOpen(false)} color="inherit">Cancel</Button>
          <Button onClick={saveDraft} variant="contained">{draft.id ? "Save" : "Create"}</Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}
