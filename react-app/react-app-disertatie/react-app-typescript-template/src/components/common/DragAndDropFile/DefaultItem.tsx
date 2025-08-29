import { Box } from "@mui/material";
import CloudUploadIcon from "@mui/icons-material/CloudUpload";
import { CustomText } from "../CustomText";
import { CustomFileInput } from "../CustomFileInput";

type Props = {
  handleFileChange: (arg: any) => any;
  disabled?: boolean;
};

export const DefaultItem = ({
  handleFileChange = () => {},
  disabled = false,
}: Props) => {
  return (
    <Box
      display="flex"
      alignItems="center"
      justifyContent="space-between"
      width="100%"
      height="100%"
      padding={2}
      boxSizing="border-box"
    >
      <Box
        display="flex"
        flexDirection="column"
        alignItems="center"
        sx={{ textAlign: "center" }}
      >
        <CloudUploadIcon fontSize="large" color="primary" />
        <CustomText variant="body2" data-testid="drop-file-label">
          Lipiti un fisier
        </CustomText>
      </Box>
      <CustomText variant="body2">sau</CustomText>
      <CustomFileInput
        disabled={disabled}
        handleFileChange={handleFileChange}
        acceptedFiles=".xlsx"
      />
    </Box>
  );
};
