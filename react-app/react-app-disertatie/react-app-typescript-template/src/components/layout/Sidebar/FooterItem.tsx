import { Box } from "@mui/material";
import { CustomText } from "../../common/CustomText";

type Props = {
  shrink: boolean;
};

export const FooterItem = ({ shrink }: Props) => {
  return (
    <Box
      display="flex"
      alignItems="center"
      justifyContent="flex-end"
      flexDirection="column"
      width="auto"
      padding={1}
      gap={1}
    >
      {!shrink && <CustomText color="white">Footer content</CustomText>}
    </Box>
  );
};
