import { Box, BoxProps } from "@mui/material";
import { Colors } from "../../constants/Colors";

type Props = BoxProps;

export const PageWrapper = ({ children, ...props }: Props) => {
  return (
    <Box
      display="flex"
      width="100%"
      height="100%"
      flexDirection="column"
      boxSizing="border-box"
      padding={3}
      gap={2}
      overflow="auto"
      bgcolor={Colors.opacityGray01}
      {...props}
    >
      {children}
    </Box>
  );
};
