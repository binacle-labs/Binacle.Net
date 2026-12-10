# frozen_string_literal: true

module Binacle
  module Docs
    module Versions
      # Plain keys, written for whatever renders them. This gem does not know what any of them is for.
      class VersionGenerator < Jekyll::Generator
        COLLECTION = '_versions'
        FOLDER = %r{\A#{Regexp.escape(COLLECTION)}/([^/]+)/}

        safe true
        # title_suffix is read by a generator at :low. Stamp after it and the suffix is silently missing.
        priority :high

        def generate(site)
          replace_static_files(site)
          versioned = versioned_documents(site)
          return if versioned.empty?

          list = VersionList.new(site)
          list.check(versioned.map { |doc| version_of(doc) }.uniq)
          pages = stamp(site, versioned, list)
          finish(site, pages, list)
        end

        # Every page in the previous version with no page at the same path in the current one. Printed, not
        # written anywhere: it is the redirect list whoever opens a major has to write.
        def removed_pages(pages, current, previous)
          return [] if previous.nil?

          pages.missing_from(previous, current)
        end

        private

        # The folder under _versions/ is the version. Nothing in the folder, and no config block, has to say so.
        def versioned_documents(site)
          site.documents.select { |doc| folder_of(doc) }.each { |doc| doc.data['version'] ||= folder_of(doc) }
        end

        def stamp(site, versioned, list)
          stamp_urls(site, versioned)
          pages = Pages.new(versioned)
          list.stamp_urls(pages)
          versioned.each { |doc| stamp_version(doc, list) }
          stamp_version_urls(pages, versioned)
          stamp_pagers(pages, versioned)
          pages
        end

        # Every url is set by now, and each call below needs it.
        def finish(site, pages, list)
          Redirects.new(site, list.current).stamp
          check_collisions(site)
          print_removed(pages, list.current, list.previous)
        end

        # The label and tag come off the page's own version.
        def stamp_version(doc, list)
          version = version_of(doc)
          entry = list.entry(version)
          doc.data['version_label'] ||= entry['label']
          doc.data['version_tag'] ||= entry['version_tag']
          stamp_old(doc, entry['label']) unless version == list.current
        end

        # The suffix keeps an old page's title apart from the root page of the same name; the root page itself
        # carries no version in its url, so none in its title either.
        def stamp_old(doc, label)
          doc.data['title_suffix'] ||= "(#{label})"
          doc.data['robots'] ||= 'noindex, follow'
        end

        # The gem is the only place a url is decided, so a permalink a page wrote is overwritten, not kept.
        # Set before anything reads url: Jekyll memoises it on the first read and a later permalink is ignored.
        def stamp_urls(site, versioned)
          urls = Urls.new(site)
          versioned.each do |item|
            if item.is_a?(VersionedFile)
              item.url = urls.for(item)
            else
              item.data['permalink'] = urls.for(item)
            end
          end
        end

        # Every static file under _versions/ becomes one whose url can be set, in both lists Jekyll keeps it in.
        def replace_static_files(site)
          replaced = {}
          site.collections.each_value do |collection|
            collection.files.map! do |file|
              next file unless folder_of(file)

              replaced[file] = VersionedFile.from(file)
            end
          end
          site.static_files.map! { |file| replaced.fetch(file, file) }
        end

        # For the selector: where this same page is in every version, or the index of a version that lacks it.
        def stamp_version_urls(pages, versioned)
          versioned.each do |doc|
            doc.data['version_urls'] ||= pages.versions.each_with_object({}) do |version, urls|
              target = pages.counterpart(doc, version)
              urls[version] = target.url unless target.nil?
            end
          end
        end

        def stamp_pagers(pages, versioned)
          # site.documents holds a collection's static files too, and a download is no page in the menu.
          versioned.grep(Jekyll::Document).group_by { |doc| version_of(doc) }.each do |version, docs|
            Pager.new(docs, pages.index_of(version)).stamp
          end
        end

        # Jekyll only warns when two files render to one destination, and a warning is how the wrong page ships.
        def check_collisions(site)
          outputs = (site.pages + site.documents).select(&:write?)
          outputs.group_by(&:url).each_value do |files|
            next if files.size < 2

            paths = files.map { |file| file.relative_path.to_s }.sort
            raise Error, "#{paths.join(' and ')} both render at #{files.first.url}"
          end
        end

        def print_removed(pages, current, previous)
          removed = removed_pages(pages, current, previous)
          return if removed.empty?

          Jekyll.logger.info 'Docs versions:', "#{removed.size} pages in #{previous} have no counterpart in #{current}"
          removed.each { |path| Jekyll.logger.info '', "  #{previous}/#{path}" }
        end

        def folder_of(doc)
          doc.relative_path.to_s[FOLDER, 1]
        end

        def version_of(doc)
          doc.data['version'].to_s
        end
      end
    end
  end
end
