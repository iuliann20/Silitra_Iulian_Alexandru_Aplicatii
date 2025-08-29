import { Card, CardActionArea, CardContent, CardMedia, Typography, Box } from "@mui/material";
import { ProductListItemDto } from "../../api/types/response/ProductListItemDto";
import { useNavigate } from "react-router-dom";

type Props = {
  product: ProductListItemDto;
};

export default function ProductCard({ product }: Props) {
  const navigate = useNavigate();
  return (
    <Card>
      <CardActionArea onClick={() => navigate(`/product/${product.id}`)}>
        {product.mainImageUrl ? (
          <CardMedia component="img" height="180" image={product.mainImageUrl} alt={product.name} />
        ) : (
          <Box height={180} display="flex" alignItems="center" justifyContent="center" bgcolor="#f5f5f5">
            <Typography variant="body2" color="text.secondary">No image</Typography>
          </Box>
        )}
        <CardContent>
          <Typography variant="subtitle1" fontWeight={600} gutterBottom noWrap>
            {product.name}
          </Typography>
          <Typography variant="body2" color="text.secondary">€ {product.price.toFixed(2)}</Typography>
        </CardContent>
      </CardActionArea>
    </Card>
  );
}
