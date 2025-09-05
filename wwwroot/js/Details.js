let lastSubmit = 0;

document.addEventListener("DOMContentLoaded", () => {

    // LIKE BUTTON (works for dynamically added posts)
    document.addEventListener("click", async function (e) {
        if (e.target.closest(".like-btn")) {
            const btn = e.target.closest(".like-btn");
            const postId = btn.getAttribute("data-id");
            const countSpan = btn.querySelector(".like-count");

            const response = await fetch(`/Posts/Like/${postId}`, {
                method: "POST",
                headers: {
                    "X-CSRF-TOKEN": document.querySelector('input[name="__RequestVerificationToken"]')?.value || "",
                }
            });

            if (response.ok) {
                const data = await response.json();
                countSpan.textContent = data.likes;
            }
        }
    });

    // COMMENT TOGGLE BUTTON
    document.addEventListener("click", function (e) {
        if (e.target.closest(".comment-btn")) {
            const btn = e.target.closest(".comment-btn");
            const postId = btn.getAttribute("data-id");
            const actionDiv = document.getElementById(`commentsList-${postId}`);
            actionDiv.hidden = !actionDiv.hidden;
        }

        if (e.target.closest(".toggle-comments")) {
            const btn = e.target.closest(".toggle-comments");
            const postId = btn.getAttribute("data-id");
            const commentsDiv = document.getElementById("all-comments-" + postId);
            commentsDiv.hidden = !commentsDiv.hidden;
            btn.textContent = commentsDiv.hidden ? "View all comments" : "Hide comments";
        }
    });

    // COMMENT FORM SUBMISSION with AJAX. Prevent multiple rapid submissions by using a timestamp check and disabling the submit button during processing.
    document.addEventListener("submit", async function (e) {
        if (e.target.matches("form[id^='commentForm-']")) {
            if (Date.now() - lastSubmit < 1000) {
                e.preventDefault();
                return;
            }
            lastSubmit = Date.now();
            e.preventDefault();
            const submitBtn = this.querySelector("button[type='submit']");
            submitBtn.disabled = true;

            const form = e.target;
            const postId = form.getAttribute("data-post-id");
            const content = document.getElementById(`commentContent-${postId}`).value;
            const countSpan = document.querySelector(
                `.comment-btn[data-id="${postId}"] .comment-count`
            );

            try
            {
                const response = await fetch("/Comments/CreateAjax", {
                    method: "POST",
                    headers: { "Content-Type": "application/json" },
                    body: JSON.stringify({ postId, content })
                });
                document.getElementById(`commentContent-${postId}`).value = "";
                if (!response.headers.get("content-type")?.includes("application/json")) {
                    alert("⚠️ You must be logged in to perform this action.");
                    return;
                }

                else if (response.ok) {
                    const data = await response.json();

                    const commentsList = document.getElementById(`commentsList-${postId}`);
                    const newComment = document.createElement("div");
                    newComment.classList.add("comment");
                    
                    // Author
                    const authorStrong = document.createElement("strong");
                    authorStrong.textContent = data.author;
                    newComment.appendChild(authorStrong);

                    // Separator
                    newComment.appendChild(document.createTextNode(`: ${data.content} `));

                    // Date
                    const dateSmall = document.createElement("small");
                    dateSmall.classList.add("text-muted");
                    dateSmall.textContent = data.createdAt;
                    newComment.appendChild(document.createElement("br"));
                    newComment.appendChild(dateSmall);
                    commentsList.prepend(newComment);

                    countSpan.textContent = data.commentCount;
                }
                else
                    alert("Failed to add comment.");
            } finally {
                submitBtn.disabled = false;
            }
        }
    });
});
