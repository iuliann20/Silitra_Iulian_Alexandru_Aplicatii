import { CustomButton } from "./CustomButton";
import { CustomText } from "./CustomText";

type Props = {
  disabled?: boolean;
  handleFileChange: (arg: any) => any;
  acceptedFiles?: string;
  text?: string;
};

export const CustomFileInput = ({
  disabled = false,
  handleFileChange,
  acceptedFiles = "*/*",
  text = "Cauta",
}: Props) => {
  return (
    <CustomButton
      disabled={disabled}
      onClick={() => document.getElementById("file-input")?.click()}
      data-testid="browse-files-button"
    >
      <input
        id="file-input"
        type="file"
        hidden
        onChange={handleFileChange}
        accept={acceptedFiles}
      />
      <CustomText color="white">{text}</CustomText>
    </CustomButton>
  );
};
