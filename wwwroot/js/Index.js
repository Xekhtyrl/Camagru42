let currentPage = 1; 
let isLoading = false;

async function handleScroll() {
    if (isLoading) return;

    if (window.innerHeight + window.scrollY >= document.body.offsetHeight - 200) {
        isLoading = true;
        document.getElementById("loading").style.display = "block";

        const response = await fetch(`/Home/LoadPage?page=${currentPage + 1}`);
        if (response.ok) {
            const html = await response.text();

            if (html.trim() === "") {
                // nothing more to load
                window.removeEventListener("scroll", handleScroll);
                document.getElementById("loading").innerText = "No more posts";
                return;
            }

            document.getElementById("galleryContainer")
                    .insertAdjacentHTML("beforeend", html);

            currentPage++;
        } 
        else if (response.status === 204) {
            // backend explicitly says no more content
            window.removeEventListener("scroll", handleScroll);
            document.getElementById("loading").innerText = "No more posts";
            return;
        }

        document.getElementById("loading").style.display = "none";
        isLoading = false;
    }
}

window.addEventListener("scroll", handleScroll);
