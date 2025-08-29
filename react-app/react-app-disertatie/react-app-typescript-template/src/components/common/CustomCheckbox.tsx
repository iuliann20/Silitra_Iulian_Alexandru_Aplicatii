import { Checkbox, CheckboxProps, FormControlLabel } from "@mui/material";

type Props = CheckboxProps & {
  checked: boolean;
  label: string;
};

export const CustomCheckbox = ({ checked = false, onChange, label }: Props) => {
  return (
    <FormControlLabel
      control={<Checkbox checked={checked} onChange={onChange} />}
      label={label}
    />
  );
};
