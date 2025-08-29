declare global {
  interface Window {
    ENV: {
      SERVER_URL: string;
      NODE_ENV: string;
    };
  }
}

export {};
