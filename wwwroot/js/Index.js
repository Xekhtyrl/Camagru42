let currentPage = 1;
let isLoading = false;

window.addEventListener("scroll", async () => {
    console.log("Scroll event detected");
    if (isLoading) return;

    // When user is 200px from the bottom
    if (window.innerHeight + window.scrollY >= document.body.offsetHeight - 200) {
        console.log("Loading more content...");
        isLoading = true;
        document.getElementById("loading").style.display = "block";

        const response = await fetch(`/Home/LoadPage?page=${currentPage + 1}`);
        if (response.ok) {
            const html = await response.text();
            document.getElementById("galleryContainer").insertAdjacentHTML("beforeend", html);
            currentPage++;
        }
        else if (response.status === 204) {
            // no more posts
            window.removeEventListener("scroll", arguments.callee);
        }

        document.getElementById("loading").style.display = "none";

        isLoading = false;
    }
});
