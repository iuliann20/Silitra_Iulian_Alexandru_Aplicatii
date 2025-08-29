import {
  FormControl,
  InputLabel,
  MenuItem,
  Select,
  SelectProps,
} from "@mui/material";
import { Colors } from "../../constants/Colors";

interface Option {
  value: any;
  name: string;
}

type Props = SelectProps & {
  value?: any;
  options: Array<Option | null>;
  label?: string | null;
};

export const CustomSelectInput = ({
  value,
  onChange,
  options = [],
  label = null,
  ...props
}: Props) => {
  return (
    <FormControl fullWidth size="small">
      <InputLabel id="select-label">{label}</InputLabel>
      <Select
        labelId="select-label"
        value={value}
        onChange={onChange}
        label={label}
        fullWidth
        sx={{ color: Colors.text, backgroundColor: Colors.white }}
        data-testid="document-type-select"
        {...props}
      >
        {options.map((item: Option | null, index: any) => (
          <MenuItem value={item?.value} key={index}>
            {item?.name}
          </MenuItem>
        ))}
      </Select>
    </FormControl>
  );
};
