import { useState } from "react";
import { Box, Button, Paper, TextField, Typography, Link } from "@mui/material";
import { register as apiRegister, login as apiLogin, getProfile } from "../../../api/services/userService";
import { setAuthLocalStorage, setIsAuthenticatedLocalStorage, setUserLocalStorage } from "../../../store/browser/setItem";
import { useNavigate } from "react-router-dom";
import { Routes } from "../../../constants/routes";
import { useAppDispatch } from "../../../hooks/useAppDispatch";
import { setIsAuthenticated } from "../../../store/redux/slices/appSlice";

export default function RegisterPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [firstName, setFirstName] = useState("");
  const [lastName, setLastName] = useState("");
  const [phone, setPhone] = useState("");
  const [submitting, setSubmitting] = useState(false);
  const navigate = useNavigate();
  const dispatch = useAppDispatch();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
      await apiRegister({ email, password, firstName, lastName, phone });
      const auth = await apiLogin({ email, password });
      setAuthLocalStorage({
        accessToken: auth.accessToken,
        accessTokenExpiresAtUtc: auth.accessTokenExpiresAtUtc,
        refreshToken: auth.refreshToken,
        refreshTokenExpiresAtUtc: auth.refreshTokenExpiresAtUtc,
      });
      const profile = await getProfile();
      setUserLocalStorage(profile);
      setIsAuthenticatedLocalStorage(true);
      dispatch(setIsAuthenticated(true));
      navigate(Routes.default);
    } catch (err) {
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <Box display="flex" width="100%" height="100%" justifyContent="center" alignItems="center" padding={2}>
      <Paper elevation={3} sx={{ padding: 4, width: 480 }}>
        <Typography variant="h6" gutterBottom>
          Create account
        </Typography>
        <Box component="form" onSubmit={handleSubmit} display="flex" flexDirection="column" gap={2}>
          <TextField type="email" label="Email" value={email} onChange={(e) => setEmail(e.target.value)} required />
          <TextField type="password" label="Password" value={password} onChange={(e) => setPassword(e.target.value)} required />
          <TextField label="First name" value={firstName} onChange={(e) => setFirstName(e.target.value)} />
          <TextField label="Last name" value={lastName} onChange={(e) => setLastName(e.target.value)} />
          <TextField label="Phone" value={phone} onChange={(e) => setPhone(e.target.value)} />
          <Button variant="contained" type="submit" disabled={submitting}>
            {submitting ? "Creating..." : "Create account"}
          </Button>
          <Typography variant="body2">
            Already have an account?{" "}
            <Link component="button" onClick={() => navigate(Routes.authLogin)}>
              Sign in
            </Link>
          </Typography>
        </Box>
      </Paper>
    </Box>
  );
}
