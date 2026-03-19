(function () {
    const root = document.querySelector("[data-publish-notifications='true']");
    if (!root || typeof window.signalR === "undefined" || typeof window.bootstrap === "undefined") {
        return;
    }

    const storageKey = "fu-news-publish-notifications";
    const maxNotifications = 20;
    const badge = document.getElementById("publishNotificationBadge");
    const list = document.getElementById("publishNotificationsList");
    const emptyState = document.getElementById("publishNotificationsEmpty");
    const toastContainer = document.getElementById("publishNotificationsToastContainer");
    const dropdownToggle = document.getElementById("publishNotificationsToggle");
    const hubUrl = root.dataset.hubUrl;

    if (!badge || !list || !emptyState || !toastContainer || !dropdownToggle || !hubUrl) {
        return;
    }

    let notifications = readNotifications();
    renderNotifications();

    const connection = new signalR.HubConnectionBuilder()
        .withUrl(hubUrl)
        .withAutomaticReconnect()
        .build();

    connection.on("ArticlePending", (notification) => {
        addNotification(notification);
        showToast(notification);
        renderNotifications();
    });

    connection.on("ArticlePublished", (notification) => {
        if (!notification || !notification.articleId) {
            return;
        }

        removeNotification(notification.articleId);
        renderNotifications();
    });

    connection.start()
        .then(() => connection.invoke("JoinPublishQueue"))
        .catch((error) => console.error("SignalR connection failed:", error));

    dropdownToggle.addEventListener("shown.bs.dropdown", () => {
        notifications = notifications.map((item) => ({ ...item, isRead: true }));
        saveNotifications(notifications);
        renderNotifications();
    });

    function addNotification(notification) {
        const normalized = {
            articleId: notification.articleId,
            articleTitle: notification.articleTitle,
            authorName: notification.authorName,
            createdAt: notification.createdAt,
            reviewUrl: notification.reviewUrl,
            isRead: false
        };

        notifications = notifications.filter((item) => item.articleId !== normalized.articleId);
        notifications.unshift(normalized);
        notifications = notifications.slice(0, maxNotifications);
        saveNotifications(notifications);
    }

    function removeNotification(articleId) {
        notifications = notifications.filter((item) => item.articleId !== articleId);
        saveNotifications(notifications);
    }

    function readNotifications() {
        try {
            const raw = localStorage.getItem(storageKey);
            if (!raw) {
                return [];
            }

            const parsed = JSON.parse(raw);
            return Array.isArray(parsed) ? parsed : [];
        } catch {
            return [];
        }
    }

    function saveNotifications(items) {
        localStorage.setItem(storageKey, JSON.stringify(items));
    }

    function renderNotifications() {
        list.innerHTML = "";

        if (!notifications.length) {
            emptyState.classList.remove("d-none");
        } else {
            emptyState.classList.add("d-none");

            notifications.forEach((notification) => {
                const link = document.createElement("a");
                link.className = `dropdown-item notification-item${notification.isRead ? "" : " unread"}`;
                link.href = notification.reviewUrl;

                const title = document.createElement("div");
                title.className = "notification-title";
                title.textContent = notification.articleTitle;

                const meta = document.createElement("div");
                meta.className = "notification-meta";
                meta.textContent = `${notification.authorName} | ${formatDate(notification.createdAt)}`;

                link.appendChild(title);
                link.appendChild(meta);
                list.appendChild(link);
            });
        }

        const unreadCount = notifications.filter((item) => !item.isRead).length;
        badge.textContent = unreadCount > 99 ? "99+" : unreadCount.toString();
        badge.classList.toggle("d-none", unreadCount === 0);
    }

    function showToast(notification) {
        const toast = document.createElement("div");
        toast.className = "toast publish-toast";
        toast.setAttribute("role", "alert");
        toast.setAttribute("aria-live", "assertive");
        toast.setAttribute("aria-atomic", "true");

        toast.innerHTML = `
            <div class="toast-header">
                <i class="fas fa-bell text-primary me-2"></i>
                <strong class="me-auto">Pending article</strong>
                <small>${formatDate(notification.createdAt)}</small>
                <button type="button" class="btn-close" data-bs-dismiss="toast" aria-label="Close"></button>
            </div>
            <div class="toast-body">
                <div class="fw-semibold">${escapeHtml(notification.articleTitle)}</div>
                <div class="small text-muted mb-3">Submitted by ${escapeHtml(notification.authorName)}</div>
                <a class="btn btn-sm btn-primary" href="${notification.reviewUrl}">Review and publish</a>
            </div>
        `;

        toastContainer.appendChild(toast);
        const bootstrapToast = new bootstrap.Toast(toast, { delay: 6000 });
        toast.addEventListener("hidden.bs.toast", () => toast.remove());
        bootstrapToast.show();
    }

    function formatDate(value) {
        const date = new Date(value);
        if (Number.isNaN(date.getTime())) {
            return "just now";
        }

        return date.toLocaleString("en-GB", {
            day: "2-digit",
            month: "short",
            hour: "2-digit",
            minute: "2-digit"
        });
    }

    function escapeHtml(value) {
        return String(value)
            .replaceAll("&", "&amp;")
            .replaceAll("<", "&lt;")
            .replaceAll(">", "&gt;")
            .replaceAll('"', "&quot;")
            .replaceAll("'", "&#39;");
    }
})();
