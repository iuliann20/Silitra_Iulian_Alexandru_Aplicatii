# \# Aplicatie E-commerce - Disertatie

# 

# \## Cerinte

# 

# Pentru a rula aplicatia este necesar:

# 

# \- \*\*Docker Desktop\*\* instalat si pornit (ultima versiune recomandata).  

# \- \*\*Node.js + npm\*\* instalat (pentru rularea aplicatiei frontend).  

# \- Crearea unei retele Docker interne numita `ecommerce`.  

# 

# 1\. Creeaza reteaua Docker comuna(cmd):

# ```bash

# docker network create ecommerce

# 

# 

# 2\. Pornirea microserviciilor

# 

# Pentru a rula aplicatiile in containere, este necesar sa deschideti in CMD(sau terminal) fiecare folder principal al fiecarui microserviciu unde se afla fisierul docker-compose.yml si sa executati urmatoarele comenzi:

# 

# ```bash

# &nbsp;   docker-compose build

# &nbsp;   docker-compose up -d

# 

# Aceste comenzi trebuie rulate pentru fiecare microserviciu in parte, astfel incat toate containerele sa fie create si pornite.

# 

# 3\. Rularea aplicatiei frontend

# 

# Intrati in directorul aplicatiei web (react-app\\react-app-disertatie\\react-app-typescript-template) si deschideti un CMD si rulati urmatoarele comenzi:

# 

# ```bash

# &nbsp;npm install

# &nbsp;docker-compose build

# &nbsp;docker-compose up -d

# 

# &nbsp;   sau 

# &nbsp;   docker-compose up -d --build

# &nbsp;   

# Aplicatia frontend va rula pe http://localhost:3001.

# 

# 

# 

# 

