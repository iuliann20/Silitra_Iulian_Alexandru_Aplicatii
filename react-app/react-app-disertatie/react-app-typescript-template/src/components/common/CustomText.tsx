import { Typography, TypographyProps } from "@mui/material";
import { Colors } from "../../constants/Colors";

type Props = TypographyProps & {
  color?: keyof typeof Colors;
};

export const CustomText = ({ color = "text", children, ...props }: Props) => {
  return (
    <Typography sx={{ color: Colors[color] }} variant="inherit" {...props}>
      {children}
    </Typography>
  );
};
