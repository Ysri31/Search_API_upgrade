# Search Service API #

This API implements [content-api.yml](https://bitbucket.org/itmebusiness/it-ins-productmanager/src/master/content-api.yml).

## Usage ##

### Request ###

Send an HTTP POST to `/search` with a `searchQuerey` in the body. The searchQuery cna

For example:

```
{
	"searchQuery": "OM984813"
}
```

### Response ###

The response will be an array of `contentResults` similar to the following.
```
{
    "contentResults": [
        {
            "guid": "019d9ba2974e42299c2cf01010ae1e63",
            "code": "OM984813",
            "name": "Media and Technical Digest March 2020",
            "status": "00000000000000000000000000000000"
        }
    ]
}
```

## Primary Developer ##

V1 of this API was created by Thomas Betts <thomas.betts@informa.com>