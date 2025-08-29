import { Box, BoxProps } from "@mui/material";
import { Colors } from "../../constants/Colors";
import { CustomText } from "./CustomText";
import InfoIcon from "@mui/icons-material/Info";
import { PropsWithChildren } from "react";

type Props = BoxProps &
  PropsWithChildren & {
    backgroundColor?: keyof typeof Colors;
    iconColor?: keyof typeof Colors;
    textColor?: keyof typeof Colors;
    fontSize?: number;
  };

export const InfoBar = ({
  children,
  backgroundColor = "lightBlue",
  iconColor = "white",
  textColor = "white",
  fontSize = 15,
  ...props
}: Props) => {
  return (
    <Box
      display="flex"
      alignItems="center"
      padding={0.5}
      bgcolor={Colors[backgroundColor]}
      borderRadius={2}
      boxSizing="border-box"
      gap={1}
      fontSize={fontSize}
      {...props}
    >
      <InfoIcon sx={{ color: Colors[iconColor], fontSize: fontSize + 10 }} />
      <CustomText color={textColor} variant="subtitle2" fontSize={fontSize}>
        {children}
      </CustomText>
    </Box>
  );
};
