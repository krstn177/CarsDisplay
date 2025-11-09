// site.js

document.addEventListener("DOMContentLoaded", function () {
    const modal = document.getElementById("carModal");
    const modalImage = document.getElementById("modalImage");
    const modalTitle = document.getElementById("modalTitle");
    const modalDetails = document.getElementById("modalDetails");
    const closeBtn = modal.querySelector(".modal-close");

    function openModal(carData) {
        modalImage.src = carData.image;
        modalImage.alt = `${carData.make} ${carData.model}`;
        modalTitle.textContent = `${carData.make} ${carData.model} (${carData.year})`;

        modalDetails.innerHTML = `
            <p><strong>Class:</strong> ${carData.class_}</p>
            <p><strong>Drive:</strong> ${carData.drive}</p>
            <p><strong>Fuel Type:</strong> ${carData.fuel}</p>
            <p><strong>Transmission:</strong> ${carData.transmission}</p>
        `;

        modal.classList.add("open");
        modal.setAttribute("aria-hidden", "false");
        document.body.style.overflow = "hidden"; // prevent background scrolling
    }

    function closeModal() {
        modal.classList.remove("open");
        modal.setAttribute("aria-hidden", "true");
        document.body.style.overflow = "";
    }

    // Make this callable from inline onclick
    window.openCarModalFromButton = function (button) {
        const card = button.closest(".car-card");
        const carData = {
            make: card.dataset.make,
            model: card.dataset.model,
            year: card.dataset.year,
            class_: card.dataset.class,
            drive: card.dataset.drive,
            fuel: card.dataset.fuel,
            transmission: card.dataset.transmission,
            image: card.dataset.image
        };
        openModal(carData);
    };

    // Close modal with close button
    closeBtn.addEventListener("click", closeModal);

    // Close when clicking outside modal content
    modal.addEventListener("click", (event) => {
        if (event.target === modal || event.target.classList.contains("modal-wrapper")) {
            closeModal();
        }
    });

    // Close with Escape key
    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && modal.classList.contains("open")) {
            closeModal();
        }
    });
});
