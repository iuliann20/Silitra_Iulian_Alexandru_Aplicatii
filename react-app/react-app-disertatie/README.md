### `npm install` 
Install dependencies

### `npm run build`
Creates a production-ready, optimized build of your project by bundling, minifying files, and setting up the environment for production.

### `npm start`
Runs the app in the development mode.\
Open [http://localhost:3000](http://localhost:3000) to view it in the browser.

The page will reload if you make edits.\
You will also see any lint errors in the console.

### `npm run prettier`
Runs the Prettier tool on your codebase, automatically formatting your code to ensure it adheres to a consistent style.

## File Structure

project-title/  
│  
├── src/                  # Source files  
│   ├── components/       # All reusable components  
│   ├── assets/           # Static resources like images, fonts, and external CSS or JS files.  
│   ├── api/              # Contains HTTP client creation, service functions for API calls, and type definitions.  
│   ├── pages/            # Contains components that represent different routes or screens in your application. Each file corresponds to a specific URL or page on the website.  
│   ├── store/            # Contains the logic for redux and webBrowser storage  
│   ├── routing/          # Managing App Navigation  
│   ├── utils/            # Contains reusable utility or helper functions used across multiple components or modules.  
│   ├── constants/        # Contains files that define constant values used consistently throughout the application.  
│   ├── entities/         # Contains classes or interfaces representing business objects, each usually corresponding to a table in a database.  
│   ├── App.tsx           # The main component file in a React application, typically containing the layout of the application, routing information, and global state management.  
│   └── index.tsx         # The entry point of the React application. It's responsible for rendering the root component (usually App.tsx) into the DOM.  
│  
└── public/               # Static files like HTML and images  
