import { TextField, TextFieldProps } from "@mui/material";
import { Colors } from "../../constants/Colors";

type Props = TextFieldProps & {
  value?: any;
  label: string;
};

export const CustomTextInput = ({
  value = null,
  label,
  onChange,
  ...props
}: Props) => {
  return (
    <TextField
      label={label}
      value={value}
      fullWidth
      onChange={onChange}
      size="small"
      sx={{ backgroundColor: Colors.white }}
      {...props}
    />
  );
};
