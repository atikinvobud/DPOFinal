import axios from "axios"

const api = axios.create({
    baseURL: "http://localhost:5015",
    withCredentials: true
})

api.interceptors.request.use(config => {

    const token = localStorage.getItem("token")

    console.log("REQUEST:", config.url)
    console.log("TOKEN:", token)

    if (token) {
        config.headers.Authorization = `Bearer ${token}`
    }

    return config
})

api.interceptors.response.use(

    response => {

        console.log(
            "SUCCESS:",
            response.config.url,
            response.status
        )

        return response
    },

    async error => {

        console.log("FULL ERROR")
        console.log(error)

        console.log("STATUS")
        console.log(error.response?.status)

        console.log("DATA")
        console.log(error.response?.data)

        console.log("HEADERS")
        console.log(error.response?.headers)

        const originalRequest = error.config

        if (
            error.response?.status === 401 &&
            !originalRequest?._retry
        ) {

            console.log("401 DETECTED")
            console.log("TRYING REFRESH")

            originalRequest._retry = true

            try {

                const refreshResponse = await axios.post(
                    "http://localhost:5015/auth/refresh",
                    {},
                    {
                        withCredentials: true
                    }
                )

                console.log(
                    "REFRESH RESPONSE:",
                    refreshResponse.status,
                    refreshResponse.data
                )

                if (!refreshResponse.data.isSuccess) {

                    console.log("REFRESH FAILED")

                    throw new Error("Refresh failed")
                }

                const newToken =
                    refreshResponse.data.value.accessToken

                console.log("NEW TOKEN:", newToken)

                localStorage.setItem(
                    "token",
                    newToken
                )

                originalRequest.headers.Authorization =
                    `Bearer ${newToken}`

                console.log(
                    "RETRY ORIGINAL REQUEST:",
                    originalRequest.url
                )

                return api(originalRequest)

            }
            catch (refreshError) {

                console.error(
                    "REFRESH ERROR:",
                    refreshError
                )

                localStorage.removeItem("token")

                window.location.href = "/login"

                return Promise.reject(refreshError)
            }
        }

        return Promise.reject(error)
    }
)

export default api