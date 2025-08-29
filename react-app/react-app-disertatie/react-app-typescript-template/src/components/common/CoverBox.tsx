import { Box, BoxProps } from "@mui/material";
import { PropsWithChildren } from "react";
import { Colors } from "../../constants/Colors";
import { CustomText } from "./CustomText";

type Props = PropsWithChildren &
  BoxProps & {
    title?: string;
  };

export const CoverBox = ({ children, title, ...props }: Props) => {
  return (
    <Box
      display="flex"
      padding={2}
      gap={2}
      bgcolor={Colors.white}
      boxSizing="border-box"
      borderRadius={2}
      flexDirection="column"
      boxShadow="rgba(0, 0, 0, 0.15) 0px 3px 3px 0px"
      {...props}
    >
      {title && (
        <CustomText variant="h6" alignSelf="flex-start">
          {title}
        </CustomText>
      )}
      {children}
    </Box>
  );
};
