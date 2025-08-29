import { useState } from "react";
import { Box, Button, Paper, TextField, Typography, Link } from "@mui/material";
import { login as apiLogin, getProfile } from "../../../api/services/userService";
import { setAuthLocalStorage, setIsAuthenticatedLocalStorage, setUserLocalStorage } from "../../../store/browser/setItem";
import { setIsAuthenticated } from "../../../store/redux/slices/appSlice";
import { useAppDispatch } from "../../../hooks/useAppDispatch";
import { useNavigate } from "react-router-dom";
import { Routes } from "../../../constants/routes";

export default function LoginPage() {
  const dispatch = useAppDispatch();
  const navigate = useNavigate();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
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
      <Paper elevation={3} sx={{ padding: 4, width: 380 }}>
        <Typography variant="h6" gutterBottom>
          Sign in
        </Typography>
        <Box component="form" onSubmit={handleSubmit} display="flex" flexDirection="column" gap={2}>
          <TextField
            type="email"
            label="Email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
            fullWidth
          />
          <TextField
            type="password"
            label="Password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            required
            fullWidth
          />
          <Button variant="contained" type="submit" disabled={submitting}>
            {submitting ? "Signing in..." : "Sign in"}
          </Button>
          <Typography variant="body2">
            No account?{" "}
            <Link component="button" onClick={() => navigate(Routes.authRegister)}>
              Create one
            </Link>
          </Typography>
        </Box>
      </Paper>
    </Box>
  );
}
