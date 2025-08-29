import { useEffect, useMemo, useState } from "react";
import {
  Box, Paper, TextField, MenuItem, Select, InputLabel, FormControl, Button,
  Grid, Pagination, Stack, Typography
} from "@mui/material";
import { CategoryDto } from "../../api/types/response/CategoryDto";
import { ProductListItemDto } from "../../api/types/response/ProductListItemDto";
import { PagedResult } from "../../api/types/response/PagedResult";
import { SearchProductsRequest } from "../../api/types/requests/SearchProductsRequest";
import { getCategories, searchProducts } from "../../api/services/productService";
import ProductCard from "../../components/catalog/ProductCard";

const DEFAULT_PAGE_SIZE = 12;

export default function CatalogPage() {
  const [categories, setCategories] = useState<CategoryDto[]>([]);
  const [text, setText] = useState("");
  const [categoryId, setCategoryId] = useState<string>("");
  const [priceMin, setPriceMin] = useState<string>("");
  const [priceMax, setPriceMax] = useState<string>("");
  const [sortBy, setSortBy] = useState<"price" | "createdAt" | "name" | "">("");
  const [sortOrder, setSortOrder] = useState<"asc" | "desc" | "">("");
  const [pageNumber, setPageNumber] = useState(1);

  const [result, setResult] = useState<PagedResult<ProductListItemDto> | null>(null);
  const totalPages = result?.totalPages || 1;

  useEffect(() => {
    (async () => {
      const cats = await getCategories();
      setCategories(cats);
    })();
  }, []);

  const payload: SearchProductsRequest = useMemo(() => ({
    categoryId: categoryId || null,
    text: text || null,
    priceMin: priceMin ? Number(priceMin) : null,
    priceMax: priceMax ? Number(priceMax) : null,
    onlyActive: true,
    pageNumber,
    pageSize: DEFAULT_PAGE_SIZE,
    sortBy: (sortBy || null) as any,
    sortOrder: (sortOrder || null) as any,
  }), [categoryId, text, priceMin, priceMax, pageNumber, sortBy, sortOrder]);

  const doSearch = async () => {
    const data = await searchProducts(payload);
    setResult(data);
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  useEffect(() => { doSearch(); }, [pageNumber]);

  const onSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setPageNumber(1);
    await doSearch();
  };

  return (
    <Box padding={2} display="flex" gap={2} height="100%" boxSizing="border-box">
      <Paper elevation={1} sx={{ width: 320, p: 2, flexShrink: 0 }}>
        <Typography variant="h6" gutterBottom>Filters</Typography>
        <Box component="form" onSubmit={onSubmit} display="flex" flexDirection="column" gap={2}>
          <TextField
            label="Search text"
            size="small"
            value={text}
            onChange={e => setText(e.target.value)}
          />
          <FormControl size="small">
            <InputLabel id="cat-label">Category</InputLabel>
            <Select
              labelId="cat-label"
              label="Category"
              value={categoryId}
              onChange={e => setCategoryId(e.target.value)}
            >
              <MenuItem value="">All</MenuItem>
              {categories.map(c => <MenuItem key={c.id} value={c.id}>{c.name}</MenuItem>)}
            </Select>
          </FormControl>
          <Box display="flex" gap={1}>
            <TextField
              label="Min €"
              size="small"
              type="number"
              value={priceMin}
              onChange={e => setPriceMin(e.target.value)}
              fullWidth
            />
            <TextField
              label="Max €"
              size="small"
              type="number"
              value={priceMax}
              onChange={e => setPriceMax(e.target.value)}
              fullWidth
            />
          </Box>
          <FormControl size="small">
            <InputLabel id="sortby-label">Sort by</InputLabel>
            <Select
              labelId="sortby-label"
              label="Sort by"
              value={sortBy}
              onChange={e => setSortBy(e.target.value as any)}
            >
              <MenuItem value="">Relevance</MenuItem>
              <MenuItem value="price">Price</MenuItem>
              <MenuItem value="createdAt">Newest</MenuItem>
              <MenuItem value="name">Name</MenuItem>
            </Select>
          </FormControl>
          <FormControl size="small" disabled={!sortBy}>
            <InputLabel id="order-label">Order</InputLabel>
            <Select
              labelId="order-label"
              label="Order"
              value={sortOrder}
              onChange={e => setSortOrder(e.target.value as any)}
            >
              <MenuItem value="">Default</MenuItem>
              <MenuItem value="asc">Asc</MenuItem>
              <MenuItem value="desc">Desc</MenuItem>
            </Select>
          </FormControl>

          <Button type="submit" variant="contained">Apply</Button>
          <Button color="inherit" onClick={() => {
            setText(""); setCategoryId(""); setPriceMin(""); setPriceMax("");
            setSortBy(""); setSortOrder(""); setPageNumber(1);
            doSearch();
          }}>Reset</Button>
        </Box>
      </Paper>

      <Box flex={1} display="flex" flexDirection="column" gap={2} overflow="auto">
        <Typography variant="h6">Products</Typography>
        <Grid container spacing={2}>
          {(result?.items || []).map(p => (
            <Grid item key={p.id} xs={12} sm={6} md={4} lg={3}>
              <ProductCard product={p} />
            </Grid>
          ))}
        </Grid>

        <Stack direction="row" justifyContent="center" py={2}>
          <Pagination
            page={pageNumber}
            onChange={(_, p) => setPageNumber(p)}
            count={totalPages}
            color="primary"
          />
        </Stack>
      </Box>
    </Box>
  );
}
