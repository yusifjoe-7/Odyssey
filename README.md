# Odyssey

**Odyssey** is a vacation host booking platform that connects property owners with people looking for places to stay. 

The platform allows owners to submit their properties for approval, while administrators review these requests before making them available to customers. Customers can browse approved hosts and make reservations based on availability.

---

## Core Features

* **Host Management:** Property owners can submit requests to add new hosts to the platform.
* **Host Approval:** Administrators can review host requests and approve or reject them.
* **Host Discovery:** Customers can browse and explore approved hosts.
* **Reservations:** Customers can reserve hosts based on their availability.
* **Reviews:** A review system is included in the project, though it is not fully functional yet.

---

## User Roles

Odyssey currently defines four user roles:

* **Customer:** Browse available hosts and make reservations.
* **Owner:** Submit host requests and manage owned properties.
* **Admin:** Review host requests and approve or reject them.
* **Superuser:** A privileged role handled at the database level. *(Note: There is currently no application command or workflow for creating superusers.)*

---

## Architecture

The project is built using **Clean Architecture** and **CQRS** to organize responsibilities and separate application concerns:

* **Clean Architecture:** Separates the application into distinct layers with clear responsibilities.
* **CQRS:** Separates read operations (`Queries`) from write operations (`Commands`).
* **MediatR:** Used to handle application requests and dispatch commands and queries.

---

## Tech Stack

* **Framework:** ASP.NET Core
* **Language:** C#
* **Database:** PostgreSQL
* **ORM:** Entity Framework Core
* **Mediator:** MediatR `12.5.0`

---

## Project Status

Odyssey is currently approaching **MVP completion**, with its first version (`V1`) expected to be released soon. Core functionality is actively under development, and certain features—such as the review system—are still being finalized.

---

## License

License information will be added later.